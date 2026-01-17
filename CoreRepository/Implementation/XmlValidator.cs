using System;
using System.Xml.Linq;
using CoreRepository.Interfaces;

namespace CoreRepository.Implementation
{
    public class XmlValidator : IContentValidator
    {
        public bool IsValid(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return false;

            try
            {
                XDocument.Parse(content);
                return true;
            }
            catch (System.Xml.XmlException)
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