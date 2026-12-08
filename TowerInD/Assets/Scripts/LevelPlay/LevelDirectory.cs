using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public static class LevelDirectory
{
    public static string fileName;

    public static List<int> selected;

    public static int startingWood;
    public static int startingBrick;
    public static int startingSteel;
}



public enum TurretType
{
    BASIC = 0,
    BOMB = 1,
    SLOW = 2,
    SNIPER = 3,
    BUFFER = 4,
    LINE = 5,
    AREA = 6
}