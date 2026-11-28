using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Synkoz
{
    public enum GpuModeR86 { Automatic, CPU, GPU } public enum GpuStatusR86 { Off, Running, Available, Fallback, Failed } public sealed class GpuProbeR86 { public GpuStatusR86 Status; public string Renderer,Version,Error; public int MaxTexture; }
    // This file MUST NOT redefine them.

    public static class GpuRenderR86
    {
        private const int Capacity = 32;
        private const int JoinMs = 2000;
        private const int MinGpuPixels = 65536;

        private static readonly object Gate = new object();
        private static readonly BlockingCollection<Action> Queue =
            new BlockingCollection<Action>(new ConcurrentQueue<Action>(), Capacity);

        private static volatile Thread _worker;
        private static GpuDeviceR86 _device;
        private static volatile bool _stopping;
        private static volatile bool _failed;private static string _lastError;

        private static volatile GpuModeR86 _mode = GpuModeR86.Automatic;
        private static long _success;
        private static long _failure;
        private static long _elapsedTicks;

        static GpuRenderR86()
        {
            try { _mode = Preferences936.Load().GpuModeR86; } catch { _mode = GpuModeR86.Automatic; }

            try
            {
                Preferences936.ChangedR2 += OnPrefsChanged;
            }
            catch { }

            try
            {
                // Ensure WinForms is initialized; otherwise skip subscribe.
                if (Application.MessageLoop || Application.OpenForms.Count >= 0)
                {
                    Application.ApplicationExit += OnAppExit;
                }
            }
            catch { }
        }

        public static GpuModeR86 Mode { get { return _mode; } }
        public static long SuccessCount { get { return Interlocked.Read(ref _success); } }
        public static long FailureCount { get { return Interlocked.Read(ref _failure); } }
        public static long ElapsedMilliseconds
        {
            get { return Interlocked.Read(ref _elapsedTicks) / TimeSpan.TicksPerMillisecond; }
        }

        public static bool IsBackendAvailable { get { return !_failed && _device != null; } }
        public static bool IsBackendFailed { get { return _failed; } }

        public static string CurrentRenderer
        {
            get
            {
                lock (Gate) { var d=_device;return d != null ? d.Renderer : null; }
            }
        }

        public static string CurrentVersion
        {
            get
            {
                lock (Gate) { var d=_device;return d != null ? d.Version : null; }
            }
        }

        public static void SetMode(GpuModeR86 mode)
        {
            _mode = mode;
            // Session-only override; persistence belongs to the settings dialog.
        }

        public static bool TryRender(int width, int height, IList<GpuLayerR86> layers, out Bitmap result)
        {
            return TryRender(width, height, layers, false, out result);
        }

        public static bool TryRender(int width, int height, IList<GpuLayerR86> layers, bool forceGpu, out Bitmap result)
        {
            result = null;
            if (width <= 0 || height <= 0 || width>8192 || height>8192 || (long)width*height>16000000 || layers == null) return false;
            if (_stopping || _failed) return false;
            if (!UseGpu(width, height, forceGpu)) return false;

            // Reentrancy: if we're already on the worker thread, run inline.
            if (Thread.CurrentThread == _worker)
            {
                Bitmap bmp = null;
                try
                {
                    if (_device == null) EnsureDeviceWorker();
                    if (_failed || _device == null) return false;
                    bmp = RenderCore(width, height, layers);
                }
                catch (Exception ex)
                {
                    MarkFailed(ex);
                    return false;
                }
                result = bmp;
                return bmp != null;
            }

            var tcs = new TaskCompletionSource<Bitmap>(TaskCreationOptions.RunContinuationsAsynchronously);

            if (!TryStartWorker()) return false;

            bool queued = false;
            try
            {
                queued = Queue.TryAdd(() =>
                {
                    if (_stopping || _failed)
                    {
                        tcs.TrySetResult(null);
                        return;
                    }
                    try
                    {
                        EnsureDeviceWorker();
                        if (_failed || _device == null)
                        {
                            tcs.TrySetResult(null);
                            return;
                        }
                        var bmp = RenderCore(width, height, layers);
                        tcs.TrySetResult(bmp);
                    }
                    catch (Exception ex)
                    {
                        MarkFailed(ex);
                        tcs.TrySetResult(null);
                    }
                });
            }
            catch (InvalidOperationException) { queued = false; }

            if (!queued)
            {
                tcs.TrySetResult(null);
                return false;
            }

            try
            {
                result = tcs.Task.Result;
                return result != null;
            }
            catch
            {
                result = null;
                return false;
            }
        }

        public static Task<GpuProbeR86> ProbeAsync()
        {
            var tcs = new TaskCompletionSource<GpuProbeR86>(TaskCreationOptions.RunContinuationsAsynchronously);

            if (_stopping)
            {
                var off = new GpuProbeR86 { Status = GpuStatusR86.Off };
                tcs.TrySetResult(off);
                return tcs.Task;
            }

            if (!TryStartWorker())
            {
                var off = new GpuProbeR86 { Status = GpuStatusR86.Off, Error = "Worker unavailable" };
                tcs.TrySetResult(off);
                return tcs.Task;
            }

            bool queued = false;
            try
            {
                queued = Queue.TryAdd(() =>
                {
                    var probe = new GpuProbeR86();
                    try
                    {
                        EnsureDeviceWorker();
                        if (_failed || _device == null)
                        {
                            probe.Status = GpuStatusR86.Failed;
                            probe.Error = _lastError ?? "Backend unavailable";
                        }
                        else
                        {
                            probe.Status = GpuStatusR86.Available;
                            probe.Renderer = _device.Renderer;
                            probe.Version = _device.Version;
                            probe.MaxTexture = _device.MaxTexture;
                        }
                    }
                    catch (Exception ex)
                    {
                        probe.Status = GpuStatusR86.Failed;
                        probe.Error = ex.Message;
                    }
                    tcs.TrySetResult(probe);
                });
            }
            catch (InvalidOperationException) { queued = false; }

            if (!queued)
            {
                var off = new GpuProbeR86 { Status = GpuStatusR86.Off, Error = "Queue closed" };
                tcs.TrySetResult(off);
            }

            return tcs.Task;
        }

        public static Task<GpuProbeR86> ResetAsync()
        {
            var tcs = new TaskCompletionSource<GpuProbeR86>(TaskCreationOptions.RunContinuationsAsynchronously);

            if (_stopping)
            {
                tcs.TrySetResult(new GpuProbeR86 { Status = GpuStatusR86.Off });
                return tcs.Task;
            }

            if (!TryStartWorker())
            {
                tcs.TrySetResult(new GpuProbeR86 { Status = GpuStatusR86.Off, Error = "Worker unavailable" });
                return tcs.Task;
            }

            bool queued = false;
            try
            {
                queued = Queue.TryAdd(() =>
                {
                    try
                    {
                        _failed = false;_lastError=null;
                        DisposeDeviceWorker();
                        EnsureDeviceWorker();
                        var probe = new GpuProbeR86();
                        if (_device == null)
                        {
                            probe.Status = GpuStatusR86.Failed;
                            probe.Error = _lastError ?? "Backend unavailable";
                        }
                        else
                        {
                            probe.Status = GpuStatusR86.Available;
                            probe.Renderer = _device.Renderer;
                            probe.Version = _device.Version;
                            probe.MaxTexture = _device.MaxTexture;
                        }
                        tcs.TrySetResult(probe);
                    }
                    catch (Exception ex)
                    {
                        _failed = true;
                        tcs.TrySetResult(new GpuProbeR86 { Status = GpuStatusR86.Failed, Error = ex.Message });
                    }
                });
            }
            catch (InvalidOperationException) { queued = false; }

            if (!queued)
            {
                tcs.TrySetResult(new GpuProbeR86 { Status = GpuStatusR86.Off, Error = "Queue closed" });
            }

            return tcs.Task;
        }

        public static void Shutdown()
        {
            Thread worker;

            lock (Gate)
            {
                if (_stopping) return;
                _stopping = true;
                worker = _worker;
            }

            try { Queue.CompleteAdding(); } catch { }

            if (worker != null && worker != Thread.CurrentThread)
            {
                try { worker.Join(JoinMs); } catch { }
            }
        }

        private static bool UseGpu(int width, int height, bool forceGpu)
        {
            var mode = _mode;
            if (mode == GpuModeR86.CPU) return false;
            if (mode == GpuModeR86.GPU) return true;
            if (forceGpu) return true;
            long pixels = (long)width * height;
            return pixels >= MinGpuPixels;
        }

        private static bool TryStartWorker()
        {
            if (_stopping) return false;
            if (_worker != null) return true;

            lock (Gate)
            {
                if (_stopping) return false;
                if (_worker != null) return true;

                var t = new Thread(WorkerLoop);
                t.IsBackground = true;
                t.Name = "GpuRenderR86";
                t.SetApartmentState(ApartmentState.STA);
                _worker = t;
                try
                {
                    t.Start();
                }
                catch
                {
                    _worker = null;
                    return false;
                }
                return true;
            }
        }

        private static void WorkerLoop()
        {
            try
            {
                foreach (var action in Queue.GetConsumingEnumerable())
                {
                    try { action(); }
                    catch (Exception ex) { LogR9.Write("GPU R86 worker job error: " + ex); }
                }
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex) { LogR9.Write("GPU R86 worker fatal: " + ex); }
            finally
            {
                DisposeDeviceWorker();
            }
        }

        // MUST be called on worker thread only.
        private static void EnsureDeviceWorker()
        {
            if (_stopping || _failed) return;
            if (_device != null) return;

            try
            {
                _device = new GpuDeviceR86();
            }
            catch (Exception ex)
            {
                MarkFailed(ex);
            }
        }

        private static void DisposeDeviceWorker()
        {
            var d = _device;
            _device = null;
            if (d != null)
            {
                try { d.Dispose(); } catch { }
            }
        }

        private static Bitmap RenderCore(int width, int height, IList<GpuLayerR86> layers)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var bmp = _device.Render(width, height, layers);
                sw.Stop();
                Interlocked.Increment(ref _success);
                Interlocked.Add(ref _elapsedTicks, sw.Elapsed.Ticks);
                return bmp;
            }
            catch (Exception ex)
            {
                sw.Stop();
                Interlocked.Increment(ref _failure);
                Interlocked.Add(ref _elapsedTicks, sw.Elapsed.Ticks);
                throw new InvalidOperationException("Render failed", ex);
            }
        }

        private static void MarkFailed(Exception ex)
        {
            if (!_failed)
            {
                _failed = true;_lastError=ex.Message;
                try { LogR9.Write("GPU R86 backend failed: " + ex); } catch { }
            }
            DisposeDeviceWorker();
        }

        private static void OnPrefsChanged()
        {
            try { _mode = Preferences936.Load().GpuModeR86; } catch { }
        }

        private static void OnAppExit(object sender, EventArgs e)
        {
            Shutdown();
        }
    }
}
