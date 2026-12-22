using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class DisplayNameAttribute : PropertyAttribute
{
    public readonly string Label;

    public DisplayNameAttribute(string label)
    {
        Label = label;
    }
}