using Microsoft.EntityFrameworkCore;

namespace TEST_TRPO.Utilities
{
    /// <summary>
    /// Утилита для безопасного удаления записей с проверкой внешних ключей
    /// </summary>
    public class DeleteHelper
    {
        /// <summary>
        /// Пытается удалить запись, перехватывая ошибки внешних ключей
        /// </summary>
        public static async Task<(bool Success, string ErrorMessage)> TryDeleteAsync<T>(
            DbContext context,
            T entity,
            string entityName) where T : class
        {
            try
            {
                context.Set<T>().Remove(entity);
                await context.SaveChangesAsync();
                return (true, null);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("REFERENCE") == true ||
                                               ex.InnerException?.Message.Contains("FOREIGN KEY") == true ||
                                               ex.InnerException?.Message.Contains("конфликт") == true ||
                                               ex.Message.Contains("REFERENCE") == true ||
                                               ex.Message.Contains("FOREIGN KEY") == true ||
                                               ex.Message.Contains("конфликт") == true)
            {
                string relatedTable = ExtractRelatedTableName(ex);
                
                if (!string.IsNullOrEmpty(relatedTable))
                {
                    return (false, $"Невозможно удалить {entityName.ToLower().First()}{entityName.Substring(1)}: запись используется в связанных данных ({relatedTable}). Сначала удалите или измените связанные записи.");
                }
                else
                {
                    return (false, $"Невозможно удалить {entityName.ToLower().First()}{entityName.Substring(1)}: запись используется в связанных данных. Сначала удалите или измените связанные записи.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Ошибка при удалении {entityName.ToLower().First()}{entityName.Substring(1)}: {ex.Message}");
            }
        }

        private static string ExtractRelatedTableName(Exception ex)
        {
            string message = ex.ToString();
            
            var patterns = new[]
            {
                @"table\s+dbo\.(\w+)",
                @"dbo\.(\w+)",
                @"""(\w+)""",
                @"(\w+)"
            };

            foreach (var pattern in patterns)
            {
                var match = System.Text.RegularExpressions.Regex.Match(message, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    string tableName = match.Groups[1].Value;
                    if (!IsTechnicalWord(tableName))
                    {
                        return tableName;
                    }
                }
            }

            return null;
        }

        private static bool IsTechnicalWord(string word)
        {
            var technicalWords = new[]
            {
                "DELETE", "INSERT", "UPDATE", "SELECT", "CONSTRAINT",
                "CONFLICT", "REFERENCE", "FOREIGN", "KEY", "PRIMARY",
                "STATEMENT", "TABLE", "COLUMN", "DATABASE", "INDEX"
            };

            return technicalWords.Contains(word.ToUpper());
        }
    }
}
