using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;

namespace CSVFileGenerator
{
    /// <summary>
    /// Flexible class to generate CSV files from headers and database data
    /// </summary>
    public class CsvGenerator
    {
        private readonly string _delimiter;
        private readonly Encoding _encoding;
        private readonly bool _includeHeaders;

        /// <summary>
        /// CsvGenerator constructor
        /// </summary>
        /// <param name="delimiter">Delimiter for the CSV (default: comma)</param>
        /// <param name="encoding">File encoding (default: UTF-8)</param>
        /// <param name="includeHeaders">Indicates whether headers should be included in the CSV</param>
        public CsvGenerator(string delimiter = ",", Encoding encoding = null, bool includeHeaders = true)
        {
            _delimiter = delimiter ?? ",";
            _encoding = encoding ?? Encoding.UTF8;
            _includeHeaders = includeHeaders;
        }

        /// <summary>
        /// Generates a CSV file from headers and a DataTable
        /// </summary>
        /// <param name="filePath">Full path of the CSV file to generate</param>
        /// <param name="headers">List of headers (column names)</param>
        /// <param name="dataTable">DataTable with the data from the database query</param>
        /// <returns>True if generated successfully, False otherwise</returns>
        public bool GenerateFromDataTable(string filePath, IEnumerable<string> headers, DataTable dataTable)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("The file path cannot be empty.", nameof(filePath));

            if (headers == null)
                throw new ArgumentNullException(nameof(headers));

            if (dataTable == null)
                throw new ArgumentNullException(nameof(dataTable));

            try
            {
                var headerList = headers.ToList();
                
                // Validate that the number of headers matches the number of DataTable columns
                if (headerList.Count != dataTable.Columns.Count)
                {
                    throw new ArgumentException(
                        $"The number of headers ({headerList.Count}) does not match the number of DataTable columns ({dataTable.Columns.Count}).");
                }

                using (var writer = new StreamWriter(filePath, false, _encoding))
                {
                    // Write headers if enabled
                    if (_includeHeaders)
                    {
                        WriteHeaders(writer, headerList);
                    }

                    // Write data
                    foreach (DataRow row in dataTable.Rows)
                    {
                        WriteRow(writer, row, headerList);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating CSV file: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Generates a CSV file from headers and a list of dictionaries
        /// </summary>
        /// <param name="filePath">Full path of the CSV file to generate</param>
        /// <param name="headers">List of headers (column names)</param>
        /// <param name="data">List of dictionaries where each dictionary represents a row</param>
        /// <returns>True if generated successfully, False otherwise</returns>
        public bool GenerateFromDictionary(string filePath, IEnumerable<string> headers, IEnumerable<Dictionary<string, object>> data)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("The file path cannot be empty.", nameof(filePath));

            if (headers == null)
                throw new ArgumentNullException(nameof(headers));

            if (data == null)
                throw new ArgumentNullException(nameof(data));

            try
            {
                var headerList = headers.ToList();
                var dataList = data.ToList();

                using (var writer = new StreamWriter(filePath, false, _encoding))
                {
                    // Write headers if enabled
                    if (_includeHeaders)
                    {
                        WriteHeaders(writer, headerList);
                    }

                    // Write data
                    foreach (var row in dataList)
                    {
                        WriteRowFromDictionary(writer, row, headerList);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating CSV file: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Generates a CSV file from headers and a list of generic objects
        /// </summary>
        /// <typeparam name="T">Type of object in the list</typeparam>
        /// <param name="filePath">Full path of the CSV file to generate</param>
        /// <param name="headers">List of headers (column names)</param>
        /// <param name="data">List of objects with the data</param>
        /// <param name="valueSelector">Function to get the value of each property according to the header</param>
        /// <returns>True if generated successfully, False otherwise</returns>
        public bool GenerateFromList<T>(string filePath, IEnumerable<string> headers, IEnumerable<T> data, Func<T, string, object> valueSelector)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("The file path cannot be empty.", nameof(filePath));

            if (headers == null)
                throw new ArgumentNullException(nameof(headers));

            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (valueSelector == null)
                throw new ArgumentNullException(nameof(valueSelector));

            try
            {
                var headerList = headers.ToList();
                var dataList = data.ToList();

                using (var writer = new StreamWriter(filePath, false, _encoding))
                {
                    // Write headers if enabled
                    if (_includeHeaders)
                    {
                        WriteHeaders(writer, headerList);
                    }

                    // Write data
                    foreach (var item in dataList)
                    {
                        WriteRowFromObject(writer, item, headerList, valueSelector);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating CSV file: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Writes the headers to the CSV file
        /// </summary>
        private void WriteHeaders(StreamWriter writer, List<string> headers)
        {
            var headerLine = string.Join(_delimiter, headers.Select(EscapeCsvField));
            writer.WriteLine(headerLine);
        }

        /// <summary>
        /// Writes a row from a DataRow
        /// </summary>
        private void WriteRow(StreamWriter writer, DataRow row, List<string> headers)
        {
            var values = new List<string>();

            for (int i = 0; i < headers.Count; i++)
            {
                var value = row[i];
                values.Add(FormatValue(value));
            }

            var line = string.Join(_delimiter, values.Select(EscapeCsvField));
            writer.WriteLine(line);
        }

        /// <summary>
        /// Writes a row from a dictionary
        /// </summary>
        private void WriteRowFromDictionary(StreamWriter writer, Dictionary<string, object> row, List<string> headers)
        {
            var values = new List<string>();

            foreach (var header in headers)
            {
                var value = row.ContainsKey(header) ? row[header] : null;
                values.Add(FormatValue(value));
            }

            var line = string.Join(_delimiter, values.Select(EscapeCsvField));
            writer.WriteLine(line);
        }

        /// <summary>
        /// Writes a row from a generic object
        /// </summary>
        private void WriteRowFromObject<T>(StreamWriter writer, T item, List<string> headers, Func<T, string, object> valueSelector)
        {
            var values = new List<string>();

            foreach (var header in headers)
            {
                var value = valueSelector(item, header);
                values.Add(FormatValue(value));
            }

            var line = string.Join(_delimiter, values.Select(EscapeCsvField));
            writer.WriteLine(line);
        }

        /// <summary>
        /// Formats a value for CSV
        /// </summary>
        private string FormatValue(object value)
        {
            if (value == null || value == DBNull.Value)
                return string.Empty;

            if (value is DateTime dateTime)
                return dateTime.ToString("yyyy-MM-dd HH:mm:ss");

            if (value is bool boolValue)
                return boolValue ? "1" : "0";

            return value.ToString();
        }

        /// <summary>
        /// Escapes a CSV field if it contains commas, quotes or line breaks
        /// </summary>
        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            // If the field contains the delimiter, quotes or line breaks, it must be wrapped in quotes
            if (field.Contains(_delimiter) || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                // Escape double quotes by duplicating them
                field = field.Replace("\"", "\"\"");
                return $"\"{field}\"";
            }

            return field;
        }
    }
}
