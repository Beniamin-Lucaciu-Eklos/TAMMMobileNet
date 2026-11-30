using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Linq.Expressions;
using System.Collections;
using RETIAMM.Contracts.Attributes;
using RETIAMM.Contracts.IValue;

namespace RETIAMM.Common.Extensions
{
    public static class AttributesExtensions
    {
        public static int GetMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            MaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(MaxLengthAttribute), false).FirstOrDefault() as MaxLengthAttribute;
            return attrMaxLength != null ? attrMaxLength.MaxLength : 0;
        }

        public static int GetPdrMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            MeteringPointIDMaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(MeteringPointIDMaxLengthAttribute), false).FirstOrDefault() as MeteringPointIDMaxLengthAttribute;
            return attrMaxLength != null ? attrMaxLength.PdrMaxLength : 0;
        }

        public static int GetPodMaxLength<TSource, TProperty>(this TSource source, Expression<Func<TSource, TProperty>> propertyLambda)
            where TSource : class, new()
            where TProperty : IValueInfo<string>
        {
            PropertyInfo propInfo = source.GetPropertyInfo(propertyLambda);
            MeteringPointIDMaxLengthAttribute attrMaxLength = propInfo.GetCustomAttributes(typeof(MeteringPointIDMaxLengthAttribute), false).FirstOrDefault() as MeteringPointIDMaxLengthAttribute;
            return attrMaxLength != null ? attrMaxLength.PodMaxLength : 0;
        }

        public static string GetWSValue(this Enum enumItem)
        {
            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            WSValueAttribute attrWSValue = fi.GetCustomAttributes(typeof(WSValueAttribute), false).FirstOrDefault() as WSValueAttribute;
            return attrWSValue != null ? attrWSValue.Value : enumItem.ToString();
        }

        public static bool SupportsDLS(this Enum enumItem)
        {
            if (enumItem == null)
                return false;

            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            SupportDLSAttribute attrValue = fi.GetCustomAttributes(typeof(SupportDLSAttribute), false).FirstOrDefault() as SupportDLSAttribute;
            return attrValue != null ? attrValue.Value : false;
        }

        public static bool SupportsDLSBeginEndSettings(this Enum enumItem)
        {
            if (enumItem == null)
                return false;

            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            SupportDLSBeginEndSettingsAttribute attrValue = fi.GetCustomAttributes(typeof(SupportDLSBeginEndSettingsAttribute), false).FirstOrDefault() as SupportDLSBeginEndSettingsAttribute;
            return attrValue != null ? attrValue.Value : false;
        }

        public static float MaxFlow(this Enum enumItem)
        {
            FieldInfo fi = enumItem.GetType().GetField(enumItem.ToString());
            MaxFlowAttribute attrValue = fi.GetCustomAttributes(typeof(MaxFlowAttribute), false).FirstOrDefault() as MaxFlowAttribute;
            return attrValue != null ? attrValue.Value : 0.0f;
        }
    }
}