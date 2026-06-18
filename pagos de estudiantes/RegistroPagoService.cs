using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace pagos_de_estudiantes
{
    public static class RegistroPagosService
    {
        private static List<PagoRegistro> registros = new();
        private static readonly string filePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "registros_pagos.json");

        public static IReadOnlyList<PagoRegistro> Registros => registros.AsReadOnly();

        public static void Load()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    var loaded = JsonSerializer.Deserialize<List<PagoRegistro>>(json);
                    registros = loaded ?? new List<PagoRegistro>();
                }
                else
                {
                    registros = new List<PagoRegistro>();
                }
            }
            catch
            {
                // En caso de error de deserialización, iniciar vacío
                registros = new List<PagoRegistro>();
            }
        }

        public static void Add(PagoRegistro registro)
        {
            registros.Add(registro);
            Save();
        }

        public static void Save()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(registros, options);
            File.WriteAllText(filePath, json);
        }

        public static int Count() => registros.Count;
    }
}
