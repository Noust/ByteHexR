using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ByteHexR
{
    public class BHR
    {
        public string SetBytes(byte[] bytes, int num)
        {
            if (num < 1 || num > 15)
                return "null";

            return string.Join(" ", bytes.Take(num).Select(b => b.ToString("X")));
        }

        public string GetAssemblyFromBytes(byte[] bytes)
        {
            Dictionary<string, string> commonOpcodes = new Dictionary<string, string>
            {
                {"90", "NOP"},
                {"89", "MOV"},
                {"8B", "MOV"},
                {"01", "ADD"},
                {"29", "SUB"},
                {"FF", "INC/DEC/CALL/JMP"},
                {"E8", "CALL"},
                {"EB", "JMP"},
                {"74", "JE/JZ"},
                {"75", "JNE/JNZ"},
                {"48", "REX.W prefix"},
                {"B8", "MOV EAX"},
                {"C3", "RET"}
            };

            StringBuilder assembly = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                string byteHex = bytes[i].ToString("X2");
                if (commonOpcodes.ContainsKey(byteHex))
                {
                    assembly.AppendLine($"{byteHex}: {commonOpcodes[byteHex]}");
                }
                else
                {
                    assembly.AppendLine($"{byteHex}: Unknown opcode");
                }
            }

            return assembly.ToString();
        }
    }
}
