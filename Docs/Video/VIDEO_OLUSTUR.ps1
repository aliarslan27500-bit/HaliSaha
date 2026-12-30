# HALI SAHA YÖNETİM SİSTEMİ - ANİMASYONLU REKLAM VİDEOSU ÜRETİCİ (en fazla 1:30)
#  1) scenes.js metinlerini Türkçe sesle (Microsoft Tolga) seslendirir
#  2) video.html animasyonunu Edge (headless) içinde 25 kare/sn olarak tek tek çizer
#     (laptop görünümü, 3B kamera, imleç, açılır pencereler, dudak senkronlu sunucu)
#  3) Seslendirme + kodla üretilmiş telifsiz müzik + efekt seslerini karıştırır (müzik konuşmada kısılır)
#  4) Windows'un kendi kodlayıcısıyla MP4 (1080p) üretir
# Kullanım:  powershell -ExecutionPolicy Bypass -File .\VIDEO_OLUSTUR.ps1
# Deneme:    .\VIDEO_OLUSTUR.ps1 -Times "2,8.5,20"   (sadece o saniyelerin karesini çıkarır)
param([string]$Times = "")
$ErrorActionPreference = 'Stop'
$here    = Split-Path -Parent $MyInvocation.MyCommand.Path
$work    = Join-Path $env:TEMP "HaliSahaVideo"
$audio   = Join-Path $work "ses"
$frames  = Join-Path $work "kare"
foreach ($d in $audio, $frames) { New-Item -ItemType Directory -Force $d | Out-Null; Remove-Item (Join-Path $d "*") -Force -ErrorAction SilentlyContinue }
foreach ($old in "_ses", "_kare") { Remove-Item (Join-Path $here $old) -Recurse -Force -ErrorAction SilentlyContinue }
$outName = "HaliSaha_Reklam.mp4"
$FPS = 25
$MaxSeconds = 90

# ---------- Sahneler ----------
$js = [IO.File]::ReadAllText((Join-Path $here "scenes.js"), [Text.Encoding]::UTF8)
$json = $js.Substring($js.IndexOf('window.SCENES')); $json = $json.Substring($json.IndexOf('['))
$json = $json.Substring(0, $json.LastIndexOf(']') + 1)
$scenes = $json | ConvertFrom-Json
$steps = @(); for ($s = 0; $s -lt $scenes.Count; $s++) { for ($k = 0; $k -lt $scenes[$s].steps.Count; $k++) { $steps += ,@($s, $k) } }
Write-Host "Sahne: $($scenes.Count)  Adım: $($steps.Count)"

# ---------- C# yardımcıları: ses analizi, miks, Edge (CDP) bağlantısı ----------
Add-Type -TypeDefinition @'
using System; using System.IO; using System.Text; using System.Threading; using System.Net.WebSockets;

public static class AdAudio
{
    const int SR = 44100; const double TAU = 2 * Math.PI;

    static void ReadWav(string path, out byte[] b, out int ch, out int sr, out int dataStart, out int frames)
    {
        b = File.ReadAllBytes(path);
        int pos = 12, bits = 16, dataLen = 0; ch = 1; sr = 22050; dataStart = -1;
        while (pos + 8 <= b.Length)
        {
            string id = Encoding.ASCII.GetString(b, pos, 4); int len = BitConverter.ToInt32(b, pos + 4);
            if (id == "fmt ") { ch = BitConverter.ToInt16(b, pos + 10); sr = BitConverter.ToInt32(b, pos + 12); bits = BitConverter.ToInt16(b, pos + 22); }
            else if (id == "data") { dataStart = pos + 8; dataLen = Math.Min(len, b.Length - dataStart); break; }
            pos += 8 + len + (len % 2);
        }
        frames = dataLen / (bits / 8 * ch);
    }

    // Kare başına normalize ses şiddeti (dudak senkronu için)
    public static double[] Envelope(string path, double win, out double seconds)
    {
        byte[] b; int ch, sr, ds, frames; ReadWav(path, out b, out ch, out sr, out ds, out frames);
        int bps = 2 * ch; seconds = (double)frames / sr;
        int w = Math.Max(1, (int)(win * sr)), n = (frames + w - 1) / w; double[] env = new double[n]; double max = 1e-9;
        for (int i = 0; i < n; i++)
        {
            double s = 0; int c = 0;
            for (int f = i * w; f < Math.Min(frames, (i + 1) * w); f++) { double v = BitConverter.ToInt16(b, ds + f * bps); s += v * v; c++; }
            env[i] = c > 0 ? Math.Sqrt(s / c) : 0; if (env[i] > max) max = env[i];
        }
        for (int i = 0; i < n; i++) env[i] /= max;
        return env;
    }

    static float[] ReadMono(string path, out int sr)
    {
        byte[] b; int ch, ds, frames; ReadWav(path, out b, out ch, out sr, out ds, out frames);
        float[] o = new float[frames]; int bps = 2 * ch;
        for (int f = 0; f < frames; f++) { double s = 0; for (int c = 0; c < ch; c++) s += BitConverter.ToInt16(b, ds + f * bps + c * 2); o[f] = (float)(s / ch / 32768.0); }
        return o;
    }

    static void Add(float[] L, float[] R, int i, double v, double pan)
    {
        if (i < 0 || i >= L.Length) return;
        L[i] += (float)(v * (1 - pan * .6)); R[i] += (float)(v * (1 + pan * .6));
    }

    // ---- Müzik: C - G - Am - F, 112 BPM, pompalanan pad, arpej + yankı, bas, davul ----
    static readonly double[][] CH = { new[] { 261.63, 329.63, 392.00 }, new[] { 246.94, 293.66, 392.00 }, new[] { 220.00, 261.63, 329.63 }, new[] { 174.61, 220.00, 261.63 } };
    static readonly double[] BASS = { 65.41, 49.00, 55.00, 43.65 };
    const double BEAT = 60.0 / 112.0;
    static double Arp(double t)
    {
        if (t < 0) return 0;
        double b = t / BEAT; int bar = ((int)(b / 4)) % 4; double e = b * 4; int idx = (int)e; double ph = e - idx;
        int[] pat = { 0, 1, 2, 1, 0, 2, 1, 2 }; double f = CH[bar][pat[idx % 8]] * (idx % 16 >= 8 ? 4 : 2);
        return (Math.Sin(TAU * f * t) + .25 * Math.Sin(TAU * f * 2 * t)) * Math.Exp(-ph * 6) * .045;
    }

    static void Sfx(float[] L, float[] R, string k, double start, Random rng)
    {
        int s0 = (int)(start * SR); double low = 0, band = 0, phase = 0;
        if (k == "whoosh" || k == "swish")
        {
            double dur = k == "whoosh" ? .6 : .38, amp = k == "whoosh" ? .5 : .3; int n = (int)(dur * SR);
            for (int i = 0; i < n; i++)
            {
                double x = (double)i / n, fc = (k == "whoosh" ? 250 : 800) + 3800 * Math.Pow(Math.Sin(Math.PI * x), 2);
                double f = 2 * Math.Sin(Math.PI * Math.Min(fc, 9000) / SR), inp = rng.NextDouble() * 2 - 1;
                low += f * band; double high = inp - low - .5 * band; band += f * high;
                Add(L, R, s0 + i, band * Math.Pow(Math.Sin(Math.PI * x), 1.5) * amp, x * 2 - 1);
            }
        }
        else if (k == "riser")
        {
            int n = (int)(1.3 * SR);
            for (int i = 0; i < n; i++)
            {
                double x = (double)i / n, fc = 200 * Math.Pow(28, x), f = 2 * Math.Sin(Math.PI * Math.Min(fc, 9000) / SR), inp = rng.NextDouble() * 2 - 1;
                low += f * band; double high = inp - low - .4 * band; band += f * high;
                phase += TAU * (180 + 620 * x * x) / SR;
                Add(L, R, s0 + i, (band * .32 + Math.Sin(phase) * .05) * x * x, 0);
            }
        }
        else if (k == "pop" || k == "pop2")
        {
            double dur = k == "pop" ? .12 : .22; int n = (int)(dur * SR);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR, x = t / dur;
                double fq = k == "pop" ? 420 + 900 * x : 260 + 560 * Math.Sqrt(x);
                phase += TAU * fq / SR;
                double a = k == "pop" ? Math.Exp(-t * 36) * .4 : Math.Exp(-t * 15) * .32;
                Add(L, R, s0 + i, (Math.Sin(phase) + .2 * Math.Sin(2 * phase)) * a * Math.Min(1, t * 800), 0);
            }
        }
        else if (k == "thud" || k == "impact")
        {
            bool big = k == "impact"; double dur = big ? .9 : .3; int n = (int)(dur * SR);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR;
                double fq = big ? 38 + 110 * Math.Exp(-t * 7) : 55 + 45 * Math.Exp(-t * 14);
                phase += TAU * fq / SR;
                double nz = rng.NextDouble() * 2 - 1; low += (nz - low) * (big ? .08 : .2);
                double v = Math.Sin(phase) * Math.Exp(-t * (big ? 4.5 : 16)) * (big ? .95 : .55) + low * Math.Exp(-t * (big ? 16 : 120)) * (big ? 1.2 : .5);
                Add(L, R, s0 + i, v, 0);
            }
        }
        else if (k == "click")
        {
            for (int rep = 0; rep < 2; rep++)
            {
                int off = s0 + (int)(rep * .055 * SR); double g = rep == 0 ? 1 : .55; int n = (int)(.035 * SR);
                for (int i = 0; i < n; i++) { double t = (double)i / SR; Add(L, R, off + i, (Math.Sin(TAU * 3100 * t) * Math.Exp(-t * 520) * .3 + (rng.NextDouble() * 2 - 1) * Math.Exp(-t * 1300) * .3) * g, .2); }
            }
        }
        else if (k == "ding" || k == "chime")
        {
            double[] notes = k == "ding" ? new[] { 1318.5, 1975.5 } : new[] { 1046.5, 1318.5, 1568.0, 2093.0 };
            double gap = k == "ding" ? .09 : .05, dec = k == "ding" ? 5.5 : 2.6, amp = k == "ding" ? .2 : .11;
            for (int j = 0; j < notes.Length; j++)
            {
                int off = s0 + (int)(j * gap * SR), n = (int)(1.8 * SR);
                for (int i = 0; i < n; i++) { double t = (double)i / SR, fq = notes[j]; Add(L, R, off + i, (Math.Sin(TAU * fq * t) + .3 * Math.Sin(TAU * fq * 2.01 * t)) * Math.Exp(-t * dec) * amp * Math.Min(1, t * 400), j % 2 == 0 ? -.4 : .4); }
            }
        }
        else if (k == "err" || k == "err2")
        {
            double fq = k == "err" ? 233 : 196;
            for (int rep = 0; rep < 2; rep++)
            {
                int off = s0 + (int)(rep * .16 * SR), n = (int)(.12 * SR);
                for (int i = 0; i < n; i++) { double t = (double)i / SR, a = Math.Min(1, t * 300) * Math.Min(1, (.12 - t) * 60); Add(L, R, off + i, Math.Tanh(3 * Math.Sin(TAU * fq * t)) * a * .14, 0); }
            }
        }
        else if (k == "buzz")
        {
            for (int rep = 0; rep < 2; rep++)
            {
                int off = s0 + (int)(rep * .28 * SR), n = (int)(.2 * SR);
                for (int i = 0; i < n; i++) { double t = (double)i / SR, a = Math.Min(1, t * 200) * Math.Min(1, (.2 - t) * 200); Add(L, R, off + i, (Math.Sin(TAU * 150 * t) + .5 * Math.Sin(TAU * 300 * t)) * a * .09, .4); }
            }
        }
    }

    // Seslendirme + müzik (konuşmada otomatik kısılır) + efektler -> stereo 16 bit WAV
    public static void Mix(string outPath, double total, string[] voices, double[] starts, string[] kinds, double[] times, double musicVol)
    {
        int n = (int)(total * SR) + 1;
        float[] V = new float[n];
        for (int i = 0; i < voices.Length; i++)
        {
            int sr; float[] v = ReadMono(voices[i], out sr); double ratio = (double)sr / SR; int off = (int)(starts[i] * SR), len = (int)(v.Length / ratio);
            for (int j = 0; j < len; j++)
            {
                double p = j * ratio; int a = (int)p; double fr = p - a;
                double s = a + 1 < v.Length ? v[a] * (1 - fr) + v[a + 1] * fr : v[Math.Min(a, v.Length - 1)];
                int q = off + j; if (q >= 0 && q < n) V[q] += (float)s;
            }
        }
        float pk = 1e-6f; for (int i = 0; i < n; i++) pk = Math.Max(pk, Math.Abs(V[i]));
        float vg = .82f / pk; for (int i = 0; i < n; i++) V[i] *= vg;

        float[] L = new float[n], R = new float[n];
        Random rng = new Random(5);
        for (int i = 0; i < kinds.Length; i++) Sfx(L, R, kinds[i], times[i], rng);

        double env = 0, att = 1 - Math.Exp(-1.0 / (.01 * SR)), rel = 1 - Math.Exp(-1.0 / (.4 * SR)), dly = .75 * BEAT;
        using (BinaryWriter w = new BinaryWriter(File.Create(outPath)))
        {
            w.Write(Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n * 4); w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16); w.Write((short)1); w.Write((short)2); w.Write(SR); w.Write(SR * 4); w.Write((short)4); w.Write((short)16);
            w.Write(Encoding.ASCII.GetBytes("data")); w.Write(n * 4);
            for (int i = 0; i < n; i++)
            {
                double t = (double)i / SR, b = t / BEAT; int bar = ((int)(b / 4)) % 4; double[] c = CH[bar];
                bool drums = t > BEAT * 8; double ph = b - Math.Floor(b), tb = ph * BEAT;
                double pump = drums ? .4 + .6 * Math.Min(1, ph * 3.5) : 1;
                double padL = 0, padR = 0;
                foreach (double f in c)
                {
                    padL += Math.Sin(TAU * f * .997 * t) + .35 * Math.Sin(TAU * f * 2 * .997 * t) + .12 * Math.Sin(TAU * f * 3 * t);
                    padR += Math.Sin(TAU * f * 1.003 * t) + .35 * Math.Sin(TAU * f * 2 * 1.003 * t) + .12 * Math.Sin(TAU * f * 3 * t);
                }
                double pg = .022 * pump * (.85 + .15 * Math.Sin(TAU * .25 * t));
                double arp = Arp(t), echo = Arp(t - dly) * .45, echo2 = Arp(t - 2 * dly) * .2;
                double e8 = b * 2, ph8 = e8 - Math.Floor(e8);
                double bass = (Math.Sin(TAU * BASS[bar] * 2 * t) + .4 * Math.Sin(TAU * BASS[bar] * 4 * t)) * Math.Exp(-ph8 * 2.2) * .17 * (drums ? pump : .6);
                double kick = drums ? Math.Sin(TAU * (48 * tb + 3.2 * (1 - Math.Exp(-28 * tb)))) * Math.Exp(-tb * 9) * .5 : 0;
                double ph2 = (b + .5) - Math.Floor(b + .5), tb2 = ph2 * BEAT;
                double hat = drums ? (rng.NextDouble() * 2 - 1) * Math.Exp(-tb2 * 65) * .05 : 0;
                double clap = (drums && ((int)Math.Floor(b)) % 2 == 1) ? (rng.NextDouble() * 2 - 1) * Math.Exp(-tb * 20) * .1 : 0;
                double fade = Math.Min(1, t / 1.2) * Math.Min(1, Math.Max(0, (total - t) / 2.5));
                double mL = (padL * pg + arp + echo + echo2 * .3 + bass + kick + hat * 1.2 + clap) * fade;
                double mR = (padR * pg + arp + echo2 + echo * .3 + bass + kick + hat * .8 + clap) * fade;

                double a = Math.Abs(V[i]); env += (a > env ? att : rel) * (a - env);
                double duck = 1 - .55 * Math.Min(1, env * 6);
                double gl = V[i] + mL * musicVol * duck + L[i], gr = V[i] + mR * musicVol * duck + R[i];
                w.Write((short)(Math.Tanh(gl * 1.05) * 32000)); w.Write((short)(Math.Tanh(gr * 1.05) * 32000));
            }
        }
    }
}

// Edge'i (headless) DevTools protokolüyle yöneten küçük istemci
public class Cdp : IDisposable
{
    ClientWebSocket ws = new ClientWebSocket(); int next = 0;
    public Cdp(string url) { ws.Options.Proxy = null; ws.ConnectAsync(new Uri(url), CancellationToken.None).Wait(); }
    public string Call(string method, string json)
    {
        int id = ++next;
        string msg = "{\"id\":" + id + ",\"method\":\"" + method + "\",\"params\":" + (string.IsNullOrEmpty(json) ? "{}" : json) + "}";
        byte[] b = Encoding.UTF8.GetBytes(msg);
        ws.SendAsync(new ArraySegment<byte>(b), WebSocketMessageType.Text, true, CancellationToken.None).Wait();
        string prefix = "{\"id\":" + id + ",";
        while (true)
        {
            string r = Receive();
            if (r.StartsWith(prefix)) { if (r.StartsWith(prefix + "\"error\"")) throw new Exception(method + ": " + r); return r; }
        }
    }
    string Receive()
    {
        MemoryStream ms = new MemoryStream(); byte[] buf = new byte[1 << 20];
        while (true)
        {
            WebSocketReceiveResult res = ws.ReceiveAsync(new ArraySegment<byte>(buf), CancellationToken.None).Result;
            ms.Write(buf, 0, res.Count); if (res.EndOfMessage) break;
        }
        return Encoding.UTF8.GetString(ms.ToArray());
    }
    public string Eval(string expr)
    {
        string r = Call("Runtime.evaluate", "{\"expression\":" + Str(expr) + ",\"awaitPromise\":true,\"returnByValue\":true}");
        if (r.Contains("\"exceptionDetails\"")) throw new Exception("JS hatası: " + r.Substring(0, Math.Min(r.Length, 1500)));
        return r;
    }
    public byte[] Shot(int quality)
    {
        string r = Call("Page.captureScreenshot", "{\"format\":\"jpeg\",\"quality\":" + quality + "}");
        int i = r.IndexOf("\"data\":\"") + 8, j = r.IndexOf('"', i);
        return Convert.FromBase64String(r.Substring(i, j - i));
    }
    public static string Str(string s)
    {
        StringBuilder sb = new StringBuilder("\"");
        foreach (char c in s) { if (c == '"' || c == '\\') sb.Append('\\').Append(c); else if (c < 32 || c > 126) sb.AppendFormat("\\u{0:x4}", (int)c); else sb.Append(c); }
        return sb.Append('"').ToString();
    }
    public void Dispose() { try { ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).Wait(2000); } catch { } ws.Dispose(); }
}
'@

# ---------- WinRT ----------
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null = [Windows.Media.SpeechSynthesis.SpeechSynthesizer, Windows.Media.SpeechSynthesis, ContentType = WindowsRuntime]
$null = [Windows.Storage.StorageFile, Windows.Storage, ContentType = WindowsRuntime]
$null = [Windows.Storage.StorageFolder, Windows.Storage, ContentType = WindowsRuntime]
$null = [Windows.Media.Editing.MediaComposition, Windows.Media.Editing, ContentType = WindowsRuntime]
$null = [Windows.Media.Editing.MediaClip, Windows.Media.Editing, ContentType = WindowsRuntime]
$null = [Windows.Media.Editing.BackgroundAudioTrack, Windows.Media.Editing, ContentType = WindowsRuntime]
$null = [Windows.Media.MediaProperties.MediaEncodingProfile, Windows.Media.MediaProperties, ContentType = WindowsRuntime]
$null = [Windows.Media.Transcoding.TranscodeFailureReason, Windows.Media.Transcoding, ContentType = WindowsRuntime]
$asTaskOp = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
  $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' } | Select-Object -First 1
$asTaskProg = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
  $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperationWithProgress`2' } | Select-Object -First 1
function Await($op, [Type]$t) { $task = $asTaskOp.MakeGenericMethod($t).Invoke($null, @($op)); $task.Wait(-1) | Out-Null; $task.Result }
function AddTo($list, $item, [Type]$t) { [System.Collections.Generic.ICollection`1].MakeGenericType($t).GetMethod('Add').Invoke($list, @($item)) | Out-Null }
function GetFile([string]$p) { Await ([Windows.Storage.StorageFile]::GetFileFromPathAsync($p)) ([Windows.Storage.StorageFile]) }

# ---------- 1) Seslendirme ----------
$say = [ordered]@{ "Excel'e" = "Eksel'e" }
$synth = New-Object Windows.Media.SpeechSynthesis.SpeechSynthesizer
$voice = [Windows.Media.SpeechSynthesis.SpeechSynthesizer]::AllVoices | Where-Object { $_.Language -eq 'tr-TR' } | Select-Object -First 1
if (-not $voice) { throw "Türkçe ses bulunamadı." }
$synth.Voice = $voice
Write-Host "Ses: $($voice.DisplayName)"

# Hazır ses dosyaları (ör. ElevenLabs): sesler\01.mp3, 02.mp3 ... (sıra = scenes.js'teki cap sırası)
# Bir cümlenin dosyası varsa o kullanılır, yoksa Tolga okur.
$null = [Windows.Media.Transcoding.MediaTranscoder, Windows.Media.Transcoding, ContentType = WindowsRuntime]
$null = [Windows.Media.Transcoding.PrepareTranscodeResult, Windows.Media.Transcoding, ContentType = WindowsRuntime]
$asTaskActProg = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
  $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncActionWithProgress`1' } | Select-Object -First 1
function ConvertTo-Wav([string]$src, [string]$dst) {
  $dir = Await ([Windows.Storage.StorageFolder]::GetFolderFromPathAsync((Split-Path $dst))) ([Windows.Storage.StorageFolder])
  $out = Await ($dir.CreateFileAsync((Split-Path $dst -Leaf), [Windows.Storage.CreationCollisionOption]::ReplaceExisting)) ([Windows.Storage.StorageFile])
  $prof = [Windows.Media.MediaProperties.MediaEncodingProfile]::CreateWav([Windows.Media.MediaProperties.AudioEncodingQuality]::High)
  $tc = New-Object Windows.Media.Transcoding.MediaTranscoder
  $prep = Await ($tc.PrepareFileTranscodeAsync((GetFile $src), $out, $prof)) ([Windows.Media.Transcoding.PrepareTranscodeResult])
  if (-not $prep.CanTranscode) { throw "Ses dosyası okunamadı: $src ($($prep.FailureReason))" }
  $task = $asTaskActProg.MakeGenericMethod([double]).Invoke($null, @($prep.TranscodeAsync())); $task.Wait(-1) | Out-Null
}
$voiceDir = Join-Path $here "sesler"
$lineNo = 0
foreach ($st in $steps) {
  $lineNo++
  $ready = $null
  if (Test-Path $voiceDir) {
    $ready = Get-ChildItem $voiceDir -File | Where-Object { $_.BaseName -eq ("{0:D2}" -f $lineNo) -and $_.Extension -match '^\.(mp3|wav|m4a|aac|wma)$' } | Select-Object -First 1
  }
  if ($ready) {
    ConvertTo-Wav $ready.FullName (Join-Path $audio ("{0:D2}_{1:D2}.wav" -f $st[0], $st[1]))
    Write-Host ("  {0:D2}: {1}" -f $lineNo, $ready.Name)
    continue
  }
  $text = $scenes[$st[0]].steps[$st[1]].cap
  foreach ($key in $say.Keys) { $text = $text.Replace($key, $say[$key]) }
  $x = [System.Security.SecurityElement]::Escape($text)
  $ssml = "<speak version='1.0' xmlns='http://www.w3.org/2001/10/synthesis' xml:lang='tr-TR'><prosody rate='+12%' pitch='+6%'>$x</prosody></speak>"
  try { $stream = Await ($synth.SynthesizeSsmlToStreamAsync($ssml)) ([Windows.Media.SpeechSynthesis.SpeechSynthesisStream]) }
  catch { $stream = Await ($synth.SynthesizeTextToStreamAsync($text)) ([Windows.Media.SpeechSynthesis.SpeechSynthesisStream]) }
  $rs = [System.IO.WindowsRuntimeStreamExtensions]::AsStreamForRead($stream)
  $fs = [IO.File]::Create((Join-Path $audio ("{0:D2}_{1:D2}.wav" -f $st[0], $st[1])))
  $rs.CopyTo($fs); $fs.Close(); $rs.Close(); $stream.Dispose()
}
Write-Host "Seslendirme tamam."

# ---------- 2) Zaman çizelgesi + dudak senkronu ----------
$tlSteps = New-Object System.Collections.ArrayList
$envParts = @(); $voices = @(); $vStarts = @()
$t = 0.0
for ($i = 0; $i -lt $steps.Count; $i++) {
  $s = $steps[$i][0]; $k = $steps[$i][1]; $scn = $scenes[$s]; $cnt = $scn.steps.Count
  $wav = Join-Path $audio ("{0:D2}_{1:D2}.wav" -f $s, $k)
  $sec = 0.0; $envl = [AdAudio]::Envelope($wav, 1.0 / $FPS, [ref]$sec)
  $lead = if ($k -eq 0) { if ($s -eq 0) { 0.9 } else { 0.6 } } else { 0.2 }
  $isLast = ($s -eq $scenes.Count - 1) -and ($k -eq $cnt - 1)
  $tail = if ($isLast) { 2.8 } elseif ($k -eq $cnt - 1) { 0.4 } else { 0.25 }
  $t0 = $t; $sp0 = $t + $lead; $sp1 = $sp0 + $sec; $t1 = $sp1 + $tail
  if ($scn.type -eq 'shot' -and ($t1 - $t0) -lt 3.6) { $t1 = $t0 + 3.6 }   # imleç/tıklama/bildirim animasyonu sığsın
  [void]$tlSteps.Add([ordered]@{ s = $s; k = $k; t0 = [Math]::Round($t0, 3); sp0 = [Math]::Round($sp0, 3); sp1 = [Math]::Round($sp1, 3); t1 = [Math]::Round($t1, 3) })
  $envParts += ,@($sp0, $envl); $voices += $wav; $vStarts += $sp0
  $t = $t1
}
$total = $t
$nFrames = [int][Math]::Ceiling($total * $FPS)
$envArr = New-Object double[] ($nFrames + 2)
foreach ($ep in $envParts) { $f0 = [int][Math]::Round($ep[0] * $FPS); for ($j = 0; $j -lt $ep[1].Count; $j++) { if ($f0 + $j -lt $envArr.Length) { $envArr[$f0 + $j] = [Math]::Round($ep[1][$j], 3) } } }
Write-Host ("Toplam süre: {0:mm\:ss}  ({1} kare)" -f [TimeSpan]::FromSeconds($total), $nFrames)
if ($total -gt $MaxSeconds) { Write-Host "UYARI: Video $MaxSeconds saniyeyi aşıyor, scenes.js metnini kısaltın." -ForegroundColor Yellow }
$tlJson = (@{ fps = $FPS; total = [Math]::Round($total, 3); steps = $tlSteps; env = "@ENV@" } | ConvertTo-Json -Depth 6 -Compress)
$inv = [Globalization.CultureInfo]::InvariantCulture
$tlJson = $tlJson.Replace('"@ENV@"', "[" + [string]::Join(",", ($envArr | ForEach-Object { $_.ToString($inv) })) + "]")

# ---------- 3) Edge'i başlat ve kareleri çiz ----------
$edge = @("${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe", "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe") |
        Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { throw "Microsoft Edge bulunamadı." }
$port = 9300 + (Get-Random -Maximum 600)
$prof = Join-Path $env:TEMP ("halisaha_cdp_" + [guid]::NewGuid().ToString('N'))
$eargs = @('--headless=new', '--disable-gpu', '--no-first-run', '--no-default-browser-check', '--hide-scrollbars', '--mute-audio', '--disable-extensions', '--disable-sync',
           "--user-data-dir=`"$prof`"", "--remote-debugging-port=$port", '--window-size=1920,1080', 'about:blank')
$proc = Start-Process -FilePath $edge -ArgumentList $eargs -PassThru -WindowStyle Hidden
$cdp = $null
try {
  $wsUrl = $null
  for ($i = 0; $i -lt 60 -and -not $wsUrl; $i++) {
    try { $items = Invoke-RestMethod "http://127.0.0.1:$port/json/list" -TimeoutSec 2; $wsUrl = ($items | Where-Object { $_.type -eq 'page' -and $_.url -eq 'about:blank' } | Select-Object -First 1).webSocketDebuggerUrl } catch { }
    if (-not $wsUrl) { Start-Sleep -Milliseconds 300 }
  }
  if (-not $wsUrl) { throw "Edge DevTools bağlantısı kurulamadı." }
  $cdp = [Cdp]::new([string]$wsUrl)
  $null = $cdp.Call('Emulation.setDeviceMetricsOverride', '{"width":1920,"height":1080,"deviceScaleFactor":1,"mobile":false}')
  $null = $cdp.Call('Page.enable', '{}')
  $url = ([Uri](Join-Path $here "video.html")).AbsoluteUri + "?render=1"
  $null = $cdp.Call('Page.navigate', '{"url":' + [Cdp]::Str($url) + '}')
  Start-Sleep -Milliseconds 500
  $null = $cdp.Eval("new Promise(function(r){(function c(){ if(document.readyState==='complete' && window.setup) r(1); else setTimeout(c,50); })();})")
  $null = $cdp.Eval("setup($tlJson)")
  $sfx = ($cdp.Eval("JSON.stringify(SFX)") | ConvertFrom-Json).result.result.value | ConvertFrom-Json
  Write-Host "Efekt sesi: $($sfx.Count)"

  if ($Times) {
    $testDir = Join-Path $work "test"; New-Item -ItemType Directory -Force $testDir | Out-Null
    foreach ($tm in ($Times -split ',')) {
      $null = $cdp.Eval("renderAt($([double]::Parse($tm.Trim(), [Globalization.CultureInfo]::InvariantCulture).ToString([Globalization.CultureInfo]::InvariantCulture)))")
      $p = Join-Path $testDir ("t_{0}.jpg" -f $tm.Trim().Replace('.', '_'))
      [IO.File]::WriteAllBytes($p, $cdp.Shot(88)); Write-Host "Deneme karesi: $p"
    }
    $tlSteps | ForEach-Object { "{0}/{1}  {2,6:N2} - {3,6:N2}  (konuşma {4,6:N2} - {5,6:N2})" -f $_.s, $_.k, $_.t0, $_.t1, $_.sp0, $_.sp1 } | Write-Host
    return
  }

  $sw = [Diagnostics.Stopwatch]::StartNew()
  $md5 = [Security.Cryptography.MD5]::Create()
  $plan = New-Object System.Collections.ArrayList   # @(dosya, kare sayısı)
  $lastHash = ""
  for ($f = 0; $f -lt $nFrames; $f++) {
    $null = $cdp.Eval("renderFrame($f)")
    $bytes = $cdp.Shot(90)
    $h = [BitConverter]::ToString($md5.ComputeHash($bytes))
    if ($h -eq $lastHash -and $plan.Count -gt 0) { $plan[$plan.Count - 1][1]++ }
    else {
      $p = Join-Path $frames ("f{0:D5}.jpg" -f $f); [IO.File]::WriteAllBytes($p, $bytes)
      [void]$plan.Add(@($p, 1)); $lastHash = $h
    }
    if ($f % 25 -eq 0) { Write-Progress -Activity "Kareler çiziliyor" -Status "$f / $nFrames" -PercentComplete (100 * $f / $nFrames) }
  }
  Write-Host ("Kareler tamam: {0} kare, {1} benzersiz, {2:N0} sn" -f $nFrames, $plan.Count, $sw.Elapsed.TotalSeconds)
}
finally {
  if ($cdp) { $cdp.Dispose() }
  Get-CimInstance Win32_Process -Filter "Name='msedge.exe'" | Where-Object { $_.CommandLine -like "*$prof*" } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
  Start-Sleep -Milliseconds 500
  Remove-Item $prof -Recurse -Force -ErrorAction SilentlyContinue
}

# ---------- 4) Ses miksi ----------
$mixPath = Join-Path $audio "miks.wav"
$kinds = [string[]]@($sfx | ForEach-Object { $_.k }); $tms = [double[]]@($sfx | ForEach-Object { [double]$_.t })
[AdAudio]::Mix($mixPath, $total, [string[]]$voices, [double[]]$vStarts, $kinds, $tms, 0.55)
Write-Host "Ses miksi tamam."

# ---------- 5) MP4 ----------
$comp = New-Object Windows.Media.Editing.MediaComposition
$frameTicks = [long](10000000 / $FPS)
$n = 0
foreach ($p in $plan) {
  $clip = Await ([Windows.Media.Editing.MediaClip]::CreateFromImageFileAsync((GetFile $p[0]), [TimeSpan]::FromTicks($frameTicks * $p[1]))) ([Windows.Media.Editing.MediaClip])
  AddTo $comp.Clips $clip ([Windows.Media.Editing.MediaClip])
  $n++; if ($n % 100 -eq 0) { Write-Progress -Activity "Klipler ekleniyor" -Status "$n / $($plan.Count)" -PercentComplete (100 * $n / $plan.Count) }
}
$bt = Await ([Windows.Media.Editing.BackgroundAudioTrack]::CreateFromFileAsync((GetFile $mixPath))) ([Windows.Media.Editing.BackgroundAudioTrack])
AddTo $comp.BackgroundAudioTracks $bt ([Windows.Media.Editing.BackgroundAudioTrack])

$folder = Await ([Windows.Storage.StorageFolder]::GetFolderFromPathAsync($here)) ([Windows.Storage.StorageFolder])
$outFile = Await ($folder.CreateFileAsync($outName, [Windows.Storage.CreationCollisionOption]::ReplaceExisting)) ([Windows.Storage.StorageFile])
$profile = [Windows.Media.MediaProperties.MediaEncodingProfile]::CreateMp4([Windows.Media.MediaProperties.VideoEncodingQuality]::HD1080p)
$profile.Video.Bitrate = 9000000
$profile.Video.FrameRate.Numerator = $FPS
$profile.Video.FrameRate.Denominator = 1
$profile.Audio.Bitrate = 192000
Write-Host "MP4 kodlanıyor..."
$op = $comp.RenderToFileAsync($outFile, [Windows.Media.Editing.MediaTrimmingPreference]::Precise, $profile)
$task = $asTaskProg.MakeGenericMethod([Windows.Media.Transcoding.TranscodeFailureReason], [double]).Invoke($null, @($op))
$task.Wait(-1) | Out-Null
if ($task.Result -ne [Windows.Media.Transcoding.TranscodeFailureReason]::None) { throw "Kodlama hatası: $($task.Result)" }
Write-Host "Video hazır: $(Join-Path $here $outName)" -ForegroundColor Green
