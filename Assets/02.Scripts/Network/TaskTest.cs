using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading.Tasks;

public class TaskTest : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        // Debug.Log("1. 주문 받기");
        // MakeCoffee();
        // Debug.Log("3. 다음 손님 받기");
        Debug.Log("Welcome To the Starbucks");
    }

    private async void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));

        if (Pointer.current.press.wasReleasedThisFrame)
        {
            long result = await Task.Run(MakeCoffee); // 해당 작업 Task로 바꿔야 하낟?
        }
    }

    private long MakeCoffee()
    {
        long sum = 0;

        for (long i = 0; i < 10000000000; i++)
        {
            sum += i;
        }

        Debug.Log("2. 커피 완성");
        Cube.gameObject.SetActive(false);

        return sum;
    }
}