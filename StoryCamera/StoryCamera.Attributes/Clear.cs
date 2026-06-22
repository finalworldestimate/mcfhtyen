using System;

namespace StoryCamera.Attributes;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
internal class Clear : Attribute
{
}
