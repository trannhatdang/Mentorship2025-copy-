using System;
using UnityEngine;
using UnityEditor;

[Serializable]
public class Dialogue
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField, TextAreaAttribute] string _text;
}
