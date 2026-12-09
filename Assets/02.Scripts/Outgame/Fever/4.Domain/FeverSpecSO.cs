using System;
using UnityEngine;

// 피버 기획 값(FeverSpec) 하나를 담는 기획 값 에셋.
[CreateAssetMenu(fileName = "FeverSpec", menuName = "Capybara Clicker/Fever Spec")]
public class FeverSpecSO : ScriptableObject
{
    [SerializeField] private FeverSpec _spec;

    public FeverSpec Spec => throw new NotImplementedException();
}
