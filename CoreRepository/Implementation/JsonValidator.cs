using System;
using System.Text.Json;
using CoreRepository.Interfaces;

namespace CoreRepository.Implementation
{
    public class JsonValidator : IContentValidator
    {
        public bool IsValid(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return false;

            try
            {
                using (JsonDocument.Parse(content))
                {
                    return true;
                }
            }
            catch (JsonException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}