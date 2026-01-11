using System.CommandLine;

namespace TypeConverter;

class Program
{
    static async Task<int> Main(string[] args)
    {
        Console.WriteLine("=== Parámetros de la aplicación ===");
        Console.WriteLine($"Total de argumentos: {args.Length}");
        for (int i = 0; i < args.Length; i++)
        {
            Console.WriteLine($"  args[{i}]: {args[i]}");
        }
        Console.WriteLine();

        var rootCommand = new RootCommand("Aplicación de conversión de tipos de datos");

        var conversionTypeOption = new Option<string>(
            name: "--conversion",
            description: "Tipo de conversión a realizar: int-to-short, int-to-long, float-to-int, int-to-float, int-to-double, bool-to-string, int-to-string, boxing, unboxing")
        {
            IsRequired = true
        };
        conversionTypeOption.AddAlias("-c");

        var valueOption = new Option<string>(
            name: "--value",
            description: "Valor a convertir")
        {
            IsRequired = true
        };
        valueOption.AddAlias("-v");

        var targetTypeOption = new Option<string>(
            name: "--target-type",
            description: "Tipo destino para unboxing (int, float, double, bool, string)")
        {
            IsRequired = false
        };
        targetTypeOption.AddAlias("-t");

        rootCommand.AddOption(conversionTypeOption);
        rootCommand.AddOption(valueOption);
        rootCommand.AddOption(targetTypeOption);

        rootCommand.SetHandler((conversionType, value, targetType) =>
        {
            PerformConversion(conversionType, value, targetType);
        }, conversionTypeOption, valueOption, targetTypeOption);

        return await rootCommand.InvokeAsync(args);
    }

    static void PerformConversion(string conversionType, string value, string? targetType)
    {
        Console.WriteLine("\n=== Resultado de la conversión ===");
        Console.WriteLine($"Tipo de conversión: {conversionType}");
        Console.WriteLine($"Valor original: {value}");
        Console.WriteLine();

        try
        {
            switch (conversionType.ToLower())
            {
                case "int-to-short":
                    ConvertIntToShort(value);
                    break;

                case "int-to-long":
                    ConvertIntToLong(value);
                    break;

                case "float-to-int":
                    ConvertFloatToInt(value);
                    break;

                case "int-to-float":
                    ConvertIntToFloat(value);
                    break;

                case "int-to-double":
                    ConvertIntToDouble(value);
                    break;

                case "bool-to-string":
                    ConvertBoolToString(value);
                    break;

                case "int-to-string":
                    ConvertIntToString(value);
                    break;

                case "boxing":
                    PerformBoxing(value);
                    break;

                case "unboxing":
                    if (string.IsNullOrEmpty(targetType))
                    {
                        Console.WriteLine("Error: Para unboxing debe especificar --target-type");
                        return;
                    }
                    PerformUnboxing(value, targetType);
                    break;

                default:
                    Console.WriteLine($"Tipo de conversión no reconocido: {conversionType}");
                    Console.WriteLine("Tipos válidos: int-to-short, int-to-long, float-to-int, int-to-float, int-to-double, bool-to-string, int-to-string, boxing, unboxing");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error durante la conversión: {ex.Message}");
        }
    }

    static void ConvertIntToShort(string value)
    {
        int intValue = int.Parse(value);
        short shortValue = (short)intValue;
        
        Console.WriteLine($"Tipo original: int ({intValue.GetType()})");
        Console.WriteLine($"Valor int: {intValue}");
        Console.WriteLine($"Conversión a short: {shortValue}");
        Console.WriteLine($"Tipo resultante: {shortValue.GetType()}");
    }

    static void ConvertIntToLong(string value)
    {
        int intValue = int.Parse(value);
        long longValue = intValue;
        
        Console.WriteLine($"Tipo original: int ({intValue.GetType()})");
        Console.WriteLine($"Valor int: {intValue}");
        Console.WriteLine($"Conversión a long: {longValue}");
        Console.WriteLine($"Tipo resultante: {longValue.GetType()}");
    }

    static void ConvertFloatToInt(string value)
    {
        float floatValue = float.Parse(value);
        int intValue = (int)floatValue;
        
        Console.WriteLine($"Tipo original: float ({floatValue.GetType()})");
        Console.WriteLine($"Valor float: {floatValue}");
        Console.WriteLine($"Conversión a int: {intValue}");
        Console.WriteLine($"Tipo resultante: {intValue.GetType()}");
        Console.WriteLine($"Nota: Se truncan los decimales en la conversión");
    }

    static void ConvertIntToFloat(string value)
    {
        int intValue = int.Parse(value);
        float floatValue = intValue;
        
        Console.WriteLine($"Tipo original: int ({intValue.GetType()})");
        Console.WriteLine($"Valor int: {intValue}");
        Console.WriteLine($"Conversión a float: {floatValue}");
        Console.WriteLine($"Tipo resultante: {floatValue.GetType()}");
    }

    static void ConvertIntToDouble(string value)
    {
        int intValue = int.Parse(value);
        double doubleValue = intValue;
        
        Console.WriteLine($"Tipo original: int ({intValue.GetType()})");
        Console.WriteLine($"Valor int: {intValue}");
        Console.WriteLine($"Conversión a double: {doubleValue}");
        Console.WriteLine($"Tipo resultante: {doubleValue.GetType()}");
    }

    static void ConvertBoolToString(string value)
    {
        bool boolValue = bool.Parse(value);
        string stringValue = boolValue.ToString();
        
        Console.WriteLine($"Tipo original: bool ({boolValue.GetType()})");
        Console.WriteLine($"Valor bool: {boolValue}");
        Console.WriteLine($"Conversión a string: {stringValue}");
        Console.WriteLine($"Tipo resultante: {stringValue.GetType()}");
    }

    static void ConvertIntToString(string value)
    {
        int intValue = int.Parse(value);
        string stringValue = intValue.ToString();
        
        Console.WriteLine($"Tipo original: int ({intValue.GetType()})");
        Console.WriteLine($"Valor int: {intValue}");
        Console.WriteLine($"Conversión a string: '{stringValue}'");
        Console.WriteLine($"Tipo resultante: {stringValue.GetType()}");
    }

    static void PerformBoxing(string value)
    {
        object boxedValue;
        string detectedType;

        if (int.TryParse(value, out int intVal))
        {
            boxedValue = intVal;
            detectedType = "int";
            Console.WriteLine($"Valor detectado como: {detectedType}");
            Console.WriteLine($"Valor original: {intVal}");
        }
        else if (float.TryParse(value, out float floatVal))
        {
            boxedValue = floatVal;
            detectedType = "float";
            Console.WriteLine($"Valor detectado como: {detectedType}");
            Console.WriteLine($"Valor original: {floatVal}");
        }
        else if (bool.TryParse(value, out bool boolVal))
        {
            boxedValue = boolVal;
            detectedType = "bool";
            Console.WriteLine($"Valor detectado como: {detectedType}");
            Console.WriteLine($"Valor original: {boolVal}");
        }
        else
        {
            boxedValue = value;
            detectedType = "string";
            Console.WriteLine($"Valor detectado como: {detectedType}");
            Console.WriteLine($"Valor original: '{value}'");
        }

        Console.WriteLine($"\n*** BOXING ***");
        Console.WriteLine($"Valor convertido a object (boxed): {boxedValue}");
        Console.WriteLine($"Tipo del objeto: {boxedValue.GetType()}");
        Console.WriteLine($"¿Es tipo por valor? {boxedValue.GetType().IsValueType}");
    }

    static void PerformUnboxing(string value, string targetType)
    {
        object boxedValue;

        if (int.TryParse(value, out int intVal))
        {
            boxedValue = intVal;
            Console.WriteLine($"Valor original (int) convertido a object (boxing): {boxedValue}");
        }
        else if (float.TryParse(value, out float floatVal))
        {
            boxedValue = floatVal;
            Console.WriteLine($"Valor original (float) convertido a object (boxing): {boxedValue}");
        }
        else if (bool.TryParse(value, out bool boolVal))
        {
            boxedValue = boolVal;
            Console.WriteLine($"Valor original (bool) convertido a object (boxing): {boxedValue}");
        }
        else
        {
            boxedValue = value;
            Console.WriteLine($"Valor original (string) convertido a object: {boxedValue}");
        }

        Console.WriteLine($"Tipo del objeto boxed: {boxedValue.GetType()}");

        Console.WriteLine($"\n*** UNBOXING a {targetType} ***");

        try
        {
            switch (targetType.ToLower())
            {
                case "int":
                    int unboxedInt = (int)boxedValue;
                    Console.WriteLine($"Valor después de unboxing (int): {unboxedInt}");
                    Console.WriteLine($"Tipo: {unboxedInt.GetType()}");
                    break;

                case "float":
                    float unboxedFloat = (float)boxedValue;
                    Console.WriteLine($"Valor después de unboxing (float): {unboxedFloat}");
                    Console.WriteLine($"Tipo: {unboxedFloat.GetType()}");
                    break;

                case "double":
                    double unboxedDouble = (double)boxedValue;
                    Console.WriteLine($"Valor después de unboxing (double): {unboxedDouble}");
                    Console.WriteLine($"Tipo: {unboxedDouble.GetType()}");
                    break;

                case "bool":
                    bool unboxedBool = (bool)boxedValue;
                    Console.WriteLine($"Valor después de unboxing (bool): {unboxedBool}");
                    Console.WriteLine($"Tipo: {unboxedBool.GetType()}");
                    break;

                case "string":
                    string unboxedString = (string)boxedValue;
                    Console.WriteLine($"Valor después de unboxing (string): '{unboxedString}'");
                    Console.WriteLine($"Tipo: {unboxedString.GetType()}");
                    break;

                default:
                    Console.WriteLine($"Tipo destino no soportado: {targetType}");
                    break;
            }
        }
        catch (InvalidCastException ex)
        {
            Console.WriteLine($"Error en unboxing: No se puede convertir {boxedValue.GetType()} a {targetType}");
            Console.WriteLine($"Detalle: {ex.Message}");
        }
    }
}
