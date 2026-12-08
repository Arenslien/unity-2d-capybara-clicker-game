// domain-tests.sh가 `unity command script eval --file`로 돌리는 스크립트다(Unity가 컴파일하는 에셋이 아니다).
// Unity CLI의 test run은 실패할 때 실패 이유를 돌려주지 않으므로, EditMode 테스트를 리플렉션으로 하나씩 불러
// 실패한 테스트만 「이름<TAB>종류<TAB>메시지」 줄로 돌려준다. 종류는 NotImplemented(구현이 없어서) 또는 Other다.
using System;
using System.Linq;
using System.Reflection;
using System.Text;

var result = new StringBuilder();
var assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "Assembly-CSharp-Editor");
if (assembly == null)
{
    return "ERROR\tAssembly-CSharp-Editor를 찾지 못했습니다.";
}

bool HasAttribute(MemberInfo member, string name) =>
    member.GetCustomAttributes(true).Any(a => a.GetType().Name == name);

foreach (Type type in assembly.GetTypes())
{
    MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance);
    MethodInfo[] tests = methods.Where(m => HasAttribute(m, "TestAttribute") && m.GetParameters().Length == 0).ToArray();
    if (tests.Length == 0)
    {
        continue;
    }

    MethodInfo[] setUps = methods.Where(m => HasAttribute(m, "SetUpAttribute")).ToArray();
    MethodInfo[] tearDowns = methods.Where(m => HasAttribute(m, "TearDownAttribute")).ToArray();

    foreach (MethodInfo test in tests)
    {
        object instance = Activator.CreateInstance(type);
        Exception failure = null;
        try
        {
            foreach (MethodInfo setUp in setUps) setUp.Invoke(instance, null);
            test.Invoke(instance, null);
        }
        catch (TargetInvocationException e)
        {
            failure = e.InnerException ?? e;
        }
        finally
        {
            foreach (MethodInfo tearDown in tearDowns)
            {
                try { tearDown.Invoke(instance, null); } catch { }
            }
        }

        if (failure == null || failure.GetType().Name == "IgnoreException" || failure.GetType().Name == "SuccessException")
        {
            continue;
        }

        // NotImplementedException이 밖으로 나왔거나, Assert.Throws가 기대 예외 대신 그것을 받았으면 「구현이 없어서」다
        bool notImplemented = failure is NotImplementedException
            || (failure.GetType().Name == "AssertionException" && failure.Message.Contains("System.NotImplementedException"));
        string message = failure.Message.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
        if (message.Length > 200) message = message.Substring(0, 200);
        result.Append(type.Name).Append('.').Append(test.Name).Append('\t')
            .Append(notImplemented ? "NotImplemented" : "Other").Append('\t')
            .Append(failure.GetType().Name).Append(": ").Append(message).Append('\n');
    }
}

return result.ToString();
