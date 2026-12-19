using NAudio.CoreAudioApi;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace SpotifyControl
{
    internal class AudioController
    {
        //methods
        public static float? ChangeProcessVolume(string processname, float deltaPercent)
        {
            using MMDeviceEnumerator enumerator = new MMDeviceEnumerator();
            using MMDevice device = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            var sessions = device.AudioSessionManager.Sessions;

            float? newVolume = null;

            for (int i = 0; i < sessions.Count; i += 1)
            {
                var session = sessions[i]; //check the PID of the session
                uint pid = session.GetProcessID;
                if (pid == 0) 
                    continue; // Skip sessions with unknown process ID

                try
                {
                    using Process proc = Process.GetProcessById((int)pid);
                    if (!proc.ProcessName.Equals(processname, StringComparison.OrdinalIgnoreCase))
                        continue;
                    float current = session.SimpleAudioVolume.Volume;
                    float updated = Math.Clamp(current + (deltaPercent / 100f), 0f, 1f);
                    session.SimpleAudioVolume.Volume = updated;
                    newVolume = MathF.Round(updated * 100f);
                }
                catch (ArgumentException)
                {
                    continue; // Skip sessions with no associated process
                }
            }

            return newVolume;
        }
    }
}
