using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security;
using System.Text;
using BoletaNova.Modelos;

namespace BoletaNova.Exportacion
{
    /// <summary>
    /// Crea un archivo de Excel (.xlsx) con la lista de alumnos sin necesitar
    /// Microsoft Office instalado: el archivo se arma con el formato Office Open XML.
    /// </summary>
    public static class ExportadorExcel
    {
        private static readonly string[] Encabezados =
        {
            "Nombre", "Grupo", "Calificación 1", "Calificación 2", "Calificación 3",
            "Calificación 4", "Calificación 5", "Promedio", "Estado"
        };

        public static void Exportar(string ruta, IList<Alumno> alumnos)
        {
            if (File.Exists(ruta))
            {
                File.Delete(ruta);
            }

            using (FileStream archivo = new FileStream(ruta, FileMode.CreateNew))
            using (ZipArchive zip = new ZipArchive(archivo, ZipArchiveMode.Create))
            {
                Escribir(zip, "[Content_Types].xml", TiposDeContenido());
                Escribir(zip, "_rels/.rels", RelacionesRaiz());
                Escribir(zip, "xl/workbook.xml", LibroDeTrabajo());
                Escribir(zip, "xl/_rels/workbook.xml.rels", RelacionesLibro());
                Escribir(zip, "xl/styles.xml", Estilos());
                Escribir(zip, "xl/worksheets/sheet1.xml", Hoja(alumnos));
            }
        }

        private static void Escribir(ZipArchive zip, string nombre, string contenido)
        {
            ZipArchiveEntry entrada = zip.CreateEntry(nombre, CompressionLevel.Optimal);
            using (StreamWriter escritor = new StreamWriter(entrada.Open(), new UTF8Encoding(false)))
            {
                escritor.Write(contenido);
            }
        }

        private static string TiposDeContenido()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">"
                + "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>"
                + "<Default Extension=\"xml\" ContentType=\"application/xml\"/>"
                + "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>"
                + "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>"
                + "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>"
                + "</Types>";
        }

        private static string RelacionesRaiz()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/>"
                + "</Relationships>";
        }

        private static string LibroDeTrabajo()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" "
                + "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">"
                + "<sheets><sheet name=\"Calificaciones\" sheetId=\"1\" r:id=\"rId1\"/></sheets>"
                + "</workbook>";
        }

        private static string RelacionesLibro()
        {
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">"
                + "<Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/>"
                + "<Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/>"
                + "</Relationships>";
        }

        private static string Estilos()
        {
            // Estilo 0: normal. Estilo 1: encabezado verde jade con texto blanco en negritas.
            // Estilo 2: número con dos decimales.
            return "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>"
                + "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">"
                + "<numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"0.00\"/></numFmts>"
                + "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font>"
                + "<font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/></font></fonts>"
                + "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>"
                + "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF0F766E\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>"
                + "<borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders>"
                + "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>"
                + "<cellXfs count=\"3\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>"
                + "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/>"
                + "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/></cellXfs>"
                + "<cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles>"
                + "</styleSheet>";
        }

        private static string Hoja(IList<Alumno> alumnos)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sb.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            sb.Append("<cols><col min=\"1\" max=\"1\" width=\"34\" customWidth=\"1\"/>");
            sb.Append("<col min=\"2\" max=\"8\" width=\"15\" customWidth=\"1\"/>");
            sb.Append("<col min=\"9\" max=\"9\" width=\"14\" customWidth=\"1\"/></cols>");
            sb.Append("<sheetData>");

            sb.Append("<row r=\"1\">");
            for (int c = 0; c < Encabezados.Length; c++)
            {
                CeldaTexto(sb, c, 1, Encabezados[c], 1);
            }
            sb.Append("</row>");

            int fila = 2;
            foreach (Alumno alumno in alumnos)
            {
                sb.Append("<row r=\"").Append(fila).Append("\">");
                CeldaTexto(sb, 0, fila, alumno.Nombre, 0);
                CeldaTexto(sb, 1, fila, alumno.Grupo, 0);
                for (int i = 0; i < Alumno.NumeroCalificaciones; i++)
                {
                    double valor = i < alumno.Calificaciones.Count ? alumno.Calificaciones[i] : 0;
                    CeldaNumero(sb, 2 + i, fila, valor, 0);
                }
                CeldaNumero(sb, 7, fila, alumno.Promedio, 2);
                CeldaTexto(sb, 8, fila, alumno.Estado, 0);
                sb.Append("</row>");
                fila++;
            }

            sb.Append("</sheetData></worksheet>");
            return sb.ToString();
        }

        private static string Referencia(int columna, int fila)
        {
            return ((char)('A' + columna)).ToString() + fila.ToString(CultureInfo.InvariantCulture);
        }

        private static void CeldaTexto(StringBuilder sb, int columna, int fila, string texto, int estilo)
        {
            sb.Append("<c r=\"").Append(Referencia(columna, fila)).Append("\" t=\"inlineStr\"");
            if (estilo > 0)
            {
                sb.Append(" s=\"").Append(estilo).Append("\"");
            }
            sb.Append("><is><t>").Append(SecurityElement.Escape(texto ?? string.Empty)).Append("</t></is></c>");
        }

        private static void CeldaNumero(StringBuilder sb, int columna, int fila, double valor, int estilo)
        {
            sb.Append("<c r=\"").Append(Referencia(columna, fila)).Append("\"");
            if (estilo > 0)
            {
                sb.Append(" s=\"").Append(estilo).Append("\"");
            }
            sb.Append("><v>").Append(valor.ToString(CultureInfo.InvariantCulture)).Append("</v></c>");
        }
    }
}
