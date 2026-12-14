using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BookJourney.Infrastructure.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(Enum value)
        {
            var member = value.GetType().GetMember(value.ToString())[0];

            var attribute = (DisplayAttribute?)Attribute.GetCustomAttribute(
                member, typeof(DisplayAttribute));

            return attribute?.Name ?? value.ToString();
        }
    }
}
