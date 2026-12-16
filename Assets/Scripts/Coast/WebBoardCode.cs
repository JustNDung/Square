#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Scripting;

namespace Square.Coast
{
    // Browser clipboard access is often restricted in embedded games.
    public sealed class WebBoardCode : MonoBehaviour
    {
        [DllImport("__Internal")]
        static extern void SquareShowCode(string target, string code);

        Action<string> receive;

        public void Open(string code, Action<string> onPaste = null)
        {
            receive = onPaste;
            SquareShowCode(gameObject.name, code);
        }

        [Preserve]
        public void CloseCode(string code)
        {
            var callback = receive;
            receive = null;
            if (!string.IsNullOrWhiteSpace(code)) callback?.Invoke(code);
        }
    }
}
#endif
