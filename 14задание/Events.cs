using System;
using System.IO;
using System.Runtime.CompilerServices;

// Создать файл для записи событий
class showEvents
{

    public static event Action<string> actLog;
    private static StreamWriter m_StreamWriter = null;

    public static void Init()
    {
        string szFileName = "";

        DateTime now = DateTime.Now;
        szFileName = now.ToString();
        szFileName = szFileName.Replace(':', '_');

        m_StreamWriter = new StreamWriter("Logs\\" + szFileName + ".txt");

        actLog += (str) => {

            string szNowTime = now.Hour.ToString() + ":" + now.Minute.ToString() + ":" + now.Second.ToString();
            string szPrefix = "[" + szNowTime + "] | ";

            str += "\n";

            m_StreamWriter.Write(szPrefix + str);
        };
    }

    public static void Shutdown()
    {

        if (m_StreamWriter != null)
            m_StreamWriter.Close();
    }

    public static void CallEvent(string message, bool bWriteLine = true)
    {
        if (m_StreamWriter == null)
            return;

        actLog.Invoke(message);
    }
}