using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation
{
    /// <summary>
    /// Helper Class for running external programs
    /// </summary>
    public class RunCmd : IDisposable
    {
        private ProcessStartInfo info = null;
        private Process process = null;
        private string output = null;


        public RunCmd(string fileName, params string[] arguments) 
        {
            info = new ProcessStartInfo(fileName, string.Join(" ", arguments));
            info.WorkingDirectory = System.IO.Path.GetDirectoryName(fileName);
            info.UseShellExecute = false;
            info.RedirectStandardInput = true;
            info.RedirectStandardOutput = true;
            info.RedirectStandardError = true;
            info.CreateNoWindow = true;
        }

        /// <summary>
        /// Runs the program, waits for it to exit, and captures its standard output (see <see cref="GetOutput"/>).
        /// Standard error is read and discarded so the program cannot block on a full pipe.
        /// </summary>
        /// <returns>The exit code, or -1 if the process could not be started.</returns>
        public int Execute()
        {
            this.process = Process.Start(info);

            if (process != null)
            {
                process.ErrorDataReceived += (sender, e) => { };
                process.BeginErrorReadLine();
                process.StandardInput.Close();
                output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                return process.ExitCode;
            }

            return -1;
        }

        public string GetArguments()
        {
            return info.Arguments;
        }
        public string GetFileName()
        {
            return info.FileName;
        }

        public string GetOutput()
        {
            return output;
        }

        public void Dispose()
        {
            if (process != null) { process.Dispose(); }
        }
    }
}
