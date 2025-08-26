using System;
using UnityEngine;

namespace Utils.Helpers
{
    public class SystemHelper
    {
        /// <summary>
        ///     Creates Guid.
        /// </summary>
        public static string CreateGuid()
        {
            return Guid.NewGuid().ToString();
        }
        
        /// <summary>
        ///     Saves to clipboard.
        /// </summary>
        public static void SaveToClipBoard(string text)
        {
            GUIUtility.systemCopyBuffer = text;
#if UNITY_WEBGL
            WebGLCopyAndPasteAPI.SaveToClipboard(text);
#endif
        }
    }
}