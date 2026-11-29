using System.Globalization;
using CactusLang.Model.Types;
using CactusLang.Model.Types.Literals;

namespace CactusLang.Util;

public enum FloatCategory {
    P_NAN,
    N_NAN,
    SINGLE,
    DOUBLE
}

public class FloatLiteralValue {
    public double Value { get; }
    public float FloatValue { get; }
    public double DoubleValue { get; }
    public FloatCategory Category { get; }


    private FloatLiteralValue(double value, FloatCategory category, float floatValue, double doubleValue) {
        Value = value;
        Category = FloatCategory.DOUBLE;
        FloatValue = float.NaN;
        DoubleValue = value;
    }

    public static FloatLiteralValue GetF32(float value) {
        return new FloatLiteralValue(
            category: FloatCategory.SINGLE,
            value: value,
            floatValue: value,
            doubleValue: double.NaN
        );
    }
    public static  FloatLiteralValue GetF64(double value) {
        return new FloatLiteralValue(
            category: FloatCategory.DOUBLE,
            value: value,
            floatValue: (float)value,
            doubleValue: value
        );
    }

    // ReSharper disable once InconsistentNaming
    public static FloatLiteralValue NAN = new FloatLiteralValue(
        category: FloatCategory.P_NAN,
        value: double.NaN,
        floatValue: float.NaN,
        doubleValue: double.NaN
    );
}

public static class FloatParser {
    public static FloatLiteralValue? Parse(string rawText) {
        FloatCategory type = FloatCategory.P_NAN;
        string text = rawText.Replace("_", "");
        char lastChar = text.ToLower()[^1];

        if (lastChar == LiteralIntegerType.FLOAT_POSTFIX_SINGLE) {
            type = FloatCategory.SINGLE;
            text = rawText.Substring(0, text.Length - 1);
        }
        else if (lastChar == LiteralIntegerType.FLOAT_POSTFIX_DOUBLE) {
            type = FloatCategory.DOUBLE;
            text = rawText.Substring(0, text.Length - 1);
        }
        else {
            return null;
        }

        double value;
        try {
            value = double.Parse(text, CultureInfo.InvariantCulture);
        }
        catch (Exception) {
            return FloatLiteralValue.NAN;
        }

        return type switch {
            FloatCategory.SINGLE => FloatLiteralValue.GetF32((float)value),
            FloatCategory.DOUBLE => FloatLiteralValue.GetF64(value),
            _ => FloatLiteralValue.NAN
        };
    }
}