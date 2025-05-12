using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SaveSystem.NewSaveScripts.Utility {
    /// <summary>
    /// This class is responsible for encrypting and decrypting strings using the enchantment table cipher
    /// </summary>
    public static class EnchantmentTableCipher
    {
        // Enchantment table cipher alphabet
        private static readonly Dictionary<char, char> SgaAlphabet = new()
        {
            {'a', 'ᔑ'}, {'b', 'ʖ'}, {'c', 'ᓵ'}, {'d', '↸'}, {'e', 'ᒷ'}, {'f', '⎓'}, {'g', '⊣'}, {'h', '⍑'},
            {'i', '╎'}, {'j', '⋮'}, {'k', 'ꖌ'}, {'l', 'ꖎ'}, {'m', 'ᒲ'}, {'n', 'リ'}, {'o', '*'}, {'p', '!'},
            {'q', '¡'}, {'r', 'ᑑ'}, {'s', '∷'}, {'t', 'ᓭ'}, {'u', 'ℸ'}, {'v', '⚍'}, {'w', '⍊'}, {'x', '⊰'}, 
            {'y', '⊱'}, {'z', '⨅'}, {' ', ' '}
        };
    
        // Reverse lookup dictionary
        private static readonly Dictionary<char, char> ReverseSgaAlphabet = new();

        /// <summary>
        /// Constructor
        /// </summary>
        static EnchantmentTableCipher()
        {
            // Build reverse lookup dictionary
            foreach (var pair in SgaAlphabet)
            {
                ReverseSgaAlphabet[pair.Value] = pair.Key;
            }
        }

        /// <summary>
        /// Encrypts a string using the enchantment table cipher
        /// </summary>
        /// <param name="input">The input to encrypt</param>
        /// <returns>Returns the sga encrypted string </returns>
        private static string Encrypt(string input)
        {
            var encrypted = new char[input.Length];
            for (var i = 0; i < input.Length; i++)
            {
                var character = char.Parse(input[i].ToString());
                encrypted[i] = SgaAlphabet.ContainsKey(character) ? SgaAlphabet[character] : character;
            }
            return new string(encrypted);
        }

        /// <summary>
        /// Decrypts a string using the enchantment table cipher
        /// </summary>
        /// <param name="input">The input to decrypt</param>
        /// <returns>Returns the sga decrypted string </returns>
        private static string Decrypt(string input)
        {
            var decrypted = new char[input.Length];
            for (var i = 0; i < input.Length; i++)
            {
                decrypted[i] = ReverseSgaAlphabet.ContainsKey(input[i]) ? ReverseSgaAlphabet[input[i]] : input[i];
            }
            return new string(decrypted);
        }

        /// <summary>
        /// Saves an encrypted JSON file
        /// </summary>
        /// <param name="filePath">File path to save to</param>
        /// <param name="jsonData">Json Data to save</param>
        public static void SaveEncryptedJson(string filePath, string jsonData)
        {
            var encryptedJson = Encrypt(jsonData);
            File.WriteAllText(filePath, encryptedJson);
            Debug.Log("Encrypted JSON saved to: " + filePath);
        }

        /// <summary>
        /// Loads and decrypts a JSON file
        /// </summary>
        /// <param name="filePath">The filepath to decrypt</param>
        /// <returns>Returns readable json data</returns>
        public static string LoadAndDecryptJson(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Debug.LogError("File not found: " + filePath);
                return null;
            }

            var encryptedJson = File.ReadAllText(filePath);
            var decryptedJson = Decrypt(encryptedJson);
            Debug.Log("Decrypted JSON: " + decryptedJson);
            return decryptedJson;
        }
    }
}
