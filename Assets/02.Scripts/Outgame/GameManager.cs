using System;
using UnityEngine;

// 클릭 파워·자동 파워와 골드·젬 같은 게임 전역 값을 들고 있는 매니저
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    // 규칙 1. 매니저는 UI를 모른다.
    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
}