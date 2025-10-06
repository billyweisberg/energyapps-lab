using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace System
{
  public static class StringExtensions
  {
    public static string RemoveSpecialCharacters(this string str, char allowChar, bool LowerCase = false)
    {
      StringBuilder sb = new StringBuilder();
      foreach (char c in str)
      {
        if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == allowChar)
        {
          sb.Append(c);
        }
      }
      if (LowerCase)
      {
        return sb.ToString().ToLower();
      }
      else
      {
        return sb.ToString();
      }
    }

    public static string RemoveSpecialCharacters(this string str, char exclude)
    {
      StringBuilder sb = new StringBuilder();
      foreach (char c in str)
      {
        if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == exclude)
        {
          sb.Append(c);
        }
      }
      return sb.ToString();
    }

    public static bool isOnlyDigits(this string _string)
    {
      bool isOnlyDigits = true;

      foreach (char c in _string)
      {
        if (c < '0' || c > '9')
        {
          isOnlyDigits = false;
          break;
        }
      }

      return isOnlyDigits;
    }

    public static string RemoveWhitespaceAndNewLines(this string text)
    {
      return Regex.Replace(text, @"\t|\s{2,}|\r\n|\n|\r", " ", RegexOptions.Multiline).TrimEnd();
    }

    public static string ToAlphaNumeric(this string str, bool LowerCase = false)
    {
      StringBuilder sb = new StringBuilder();
      foreach (char c in str)
      {
        if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z'))
        {
          sb.Append(c);
        }
      }
      if (LowerCase)
      {
        return sb.ToString().ToLower();
      }
      else
      {
        return sb.ToString();
      }
    }

    public static string ToAlphaNumericWithSpace(this string str, bool LowerCase = false)
    {
      StringBuilder sb = new StringBuilder();
      foreach (char c in str)
      {
        if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == ' ')
        {
          sb.Append(c);
        }
      }
      if (LowerCase)
      {
        return sb.ToString().Trim().ToLower();
      }
      else
      {
        return sb.ToString().Trim();
      }
    }

    public static bool TryParse(this string parseString, string typeName, out object resultObject)
    {
      resultObject = null;
      if (!string.IsNullOrEmpty(parseString) && !string.IsNullOrEmpty(typeName))
      {
        switch (typeName)
        {
          case "string":
            {
              resultObject = parseString;
              return true;
            }
          case "System.String":
            {
              resultObject = parseString;
              return true;
            }
          case "bool":
            {
              bool result;
              var parsed = bool.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.Boolean":
            {
              bool result;
              var parsed = bool.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "DateTime":
            {
              DateTime result;
              var parsed = DateTime.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.DateTime":
            {
              DateTime result;
              var parsed = DateTime.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "Single":
            {
              Single result;
              var parsed = Single.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.Single":
            {
              Single result;
              var parsed = Single.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "double":
            {
              double result;
              var parsed = double.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.Double":
            {
              double result;
              var parsed = double.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "Guid":
            {
              Guid result;
              var parsed = Guid.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.Guid":
            {
              Guid result;
              var parsed = Guid.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "Int32":
            {
              Int32 result;
              var parsed = Int32.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.Int32":
            {
              Int32 result;
              var parsed = Int32.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "int":
            {
              Int32 result;
              var parsed = Int32.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "Int64":
            {
              Int64 result;
              var parsed = Int64.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.Int64":
            {
              Int64 result;
              var parsed = Int64.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "long":
            {
              Int64 result;
              var parsed = Int64.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "Decimal":
            {
              Decimal result;
              var parsed = Decimal.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "System.Decimal":
            {
              Decimal result;
              var parsed = Decimal.TryParse(parseString, out result);
              if (parsed)
                resultObject = result;
              return parsed;
            }
          case "Byte[]":
            {
              goto case "System.Byte[]";
            }
          case "System.Byte[]":
            {
              try
              {
                resultObject = Convert.FromBase64String(parseString);
                return true;
              }
              catch (Exception)
              {
                return false;
              }
            }

          default:
            return false;
        }
      }
      else
      {
        return false;
      }
    }

    //public static string EncryptUser(this string str)
    //{
    //  var data = Encoding.Unicode.GetBytes(str);
    //  byte[] encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
    //  return Convert.ToBase64String(encrypted);
    //}

    //public static string DecryptUser(this string encrypted)
    //{
    //  byte[] data = Convert.FromBase64String(encrypted);
    //  byte[] decrypted = ProtectedData.Unprotect(data, null, DataProtectionScope.CurrentUser);
    //  return Encoding.Unicode.GetString(decrypted);
    //}

    //public static string EncryptMachine(this string str)
    //{
    //  var data = Encoding.Unicode.GetBytes(str);
    //  byte[] encrypted = ProtectedData.Protect(data, null, DataProtectionScope.LocalMachine);
    //  return Convert.ToBase64String(encrypted);
    //}

    //public static string DecryptMachine(this string encrypted)
    //{
    //  byte[] data = Convert.FromBase64String(encrypted);
    //  byte[] decrypted = ProtectedData.Unprotect(data, null, DataProtectionScope.LocalMachine);
    //  return Encoding.Unicode.GetString(decrypted);
    //}

  }
}
