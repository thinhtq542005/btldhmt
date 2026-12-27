// Học phần Đồ họa máy tính (HUCE) – BTL MiniProject Đề 1: ETABS
// Giảng viên: ThS. Nguyễn Văn Hải – NCM Tin học Xây dựng
// Sinh viên: Dương Văn Tuyến – 0314968 – Lớp 68TH1
// AI-assisted: Antigravity (Gemini), 27/12/2026, sinh toàn bộ tệp (Chủ đề B: 4 chế độ hiển thị, 5 đèn trạng thái Graphics Pipeline, tham số Phong/Ánh sáng/Trong suốt & Chủ đề E: sinh 5k–20k cấu kiện, 3 công tắc tối ưu Batching/Freeze/FrustumCulling, HUD FPS, Auto-Orbit, chạy Benchmark tự động & xuất CSV), đã biên dịch & kiểm chứng.
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Microsoft.Win32;
using Tuyen.Core;
using Tuyen.Core.Performance;
using Tuyen.Core.Pipeline;

namespace Tuyen;

public partial class MainWindow
{
    private readonly SceneRenderOptions _renderOpts = new();
    private readonly FpsMonitor _fps = new();
    private readonly List<BenchmarkRow> _benchRows = new();

    private bool _perfMode, _autoOrbit, _benchRunning;
    private StructuralModel _perfModel;
    private int _perfPresetElems = 5000;
    private long _lastHudTicks;

    // UI Chủ đề B & E
    private RadioButton _rbPerf;
    private StackPanel _pnlPerf, _pipelineStagesPanel;
    private ComboBox _cbDisplayStyle, _cbScalePreset;
    private Slider _slSpecPower, _slSlabOpacity, _slLightAz, _slLightEl;
    private TextBlock _lblSpecPower, _lblSlabOpacity, _lblLightDir, _lblHud, _lblBenchTable;
    private CheckBox _chkBatch, _chkFreeze, _chkFrustum, _chkShellContour, _chkSteppedShell;
    private ToggleButton _btnAutoOrbit;
    private Button _btnRunBench, _btnExportBenchCsv;
    private ColumnDefinition _colPlan, _colSplit1;
    private UIElement _planBox, _split1El;

    private void InitPerformanceMonitor()
    {
        _fps.Reset();
        CompositionTarget.Rendering += OnCompositionRendering;
    }

    private void OnCompositionRendering(object sender, EventArgs e)
    {
        _fps.Tick();
        if (_autoOrbit && _scene != null)
        {
            _cam.Orbit(2.2, 0, 0.008);
            ApplyCameraNow();
            if (_perfMode && CurrentOptFlags().UseFrustumCulling)
            {
                var (w, h) = ViewSize();
                _scene.ApplyFrustumCulling(_cam, w, h);
            }
        }
        long now = Stopwatch.GetTimestamp();
        if ((now - _lastHudTicks) * 1000.0 / Stopwatch.Frequency >= 180)
        {
            _lastHudTicks = now;
            UpdateHud();
        }
    }

    private OptimizationFlags CurrentOptFlags() => new(
        _chkBatch?.IsChecked == true,
        _chkFreeze?.IsChecked == true,
        _chkFrustum?.IsChecked == true);

    private StackPanel BuildGraphicsPipelineGroup()
    {
        var sp = new StackPanel();
        _cbDisplayStyle = new ComboBox { Margin = new Thickness(2) };
        _cbDisplayStyle.Items.Add("1. Wireframe (Khung dây trục 1D)");
        _cbDisplayStyle.Items.Add("2. Hidden Line (Khử nét khuất Z-Buffer)");
        _cbDisplayStyle.Items.Add("3. Shaded (Extrude + Lambert Diffuse)");
        _cbDisplayStyle.Items.Add("4. Realistic (Phong Specular + 2 đèn + Alpha)");
        _cbDisplayStyle.SelectedIndex = 2;
        _cbDisplayStyle.SelectionChanged += (_, _) =>
        {
            if (_cbDisplayStyle.SelectedIndex < 0) return;
            _renderOpts.Style = (DisplayStyle)_cbDisplayStyle.SelectedIndex;
            RefreshPipelineStagePanel();
            RebuildActiveScene();
        };

        _lblSpecPower = Lbl("Độ bóng SpecularPower = 48", false, 11);
        _slSpecPower = new Slider { Minimum = 8, Maximum = 128, Value = 48, TickFrequency = 16, Margin = new Thickness(2) };
        _slSpecPower.ValueChanged += (_, _) =>
        {
            _renderOpts.SpecularPower = Math.Round(_slSpecPower.Value);
            _lblSpecPower.Text = $"Độ bóng SpecularPower = {_renderOpts.SpecularPower:0}";
            if (_renderOpts.Style == DisplayStyle.Realistic) RebuildActiveScene();
        };

        _lblSlabOpacity = Lbl("Độ đục sàn (Opacity) = 62%", false, 11);
        _slSlabOpacity = new Slider { Minimum = 0.2, Maximum = 1.0, Value = 0.62, TickFrequency = 0.1, Margin = new Thickness(2) };
        _slSlabOpacity.ValueChanged += (_, _) =>
        {
            _renderOpts.SlabOpacity = _slSlabOpacity.Value;
            _lblSlabOpacity.Text = $"Độ đục sàn (Opacity) = {_renderOpts.SlabOpacity * 100:0}%";
            if (_renderOpts.Style is DisplayStyle.Shaded or DisplayStyle.Realistic) RebuildActiveScene();
        };

        _lblLightDir = Lbl("Hướng sáng KeyLight: Az=125°, El=55°", false, 11);
        _slLightAz = new Slider { Minimum = 0, Maximum = 360, Value = 125, Margin = new Thickness(2) };
        _slLightEl = new Slider { Minimum = 15, Maximum = 80, Value = 55, Margin = new Thickness(2) };
        void OnLight()
        {
            _renderOpts.LightAzimuthDeg = Math.Round(_slLightAz.Value);
            _renderOpts.LightElevationDeg = Math.Round(_slLightEl.Value);
            _lblLightDir.Text = $"Hướng sáng KeyLight: Az={_renderOpts.LightAzimuthDeg:0}°, El={_renderOpts.LightElevationDeg:0}°";
            _scene?.UpdateLights(_renderOpts);
        }
        _slLightAz.ValueChanged += (_, _) => OnLight();
        _slLightEl.ValueChanged += (_, _) => OnLight();

        _chkGrid = new CheckBox { Content = "Hiện lưới trục (z = 0)", IsChecked = true, Margin = new Thickness(2) };
        _chkGrid.Checked += (_, _) => { _renderOpts.ShowGrid = true; RebuildActiveScene(); };
        _chkGrid.Unchecked += (_, _) => { _renderOpts.ShowGrid = false; RebuildActiveScene(); };

        _pipelineStagesPanel = new StackPanel { Margin = new Thickness(2, 4, 2, 2) };
        RefreshPipelineStagePanel();

        sp.Children.Add(_cbDisplayStyle);
        sp.Children.Add(_lblSpecPower); sp.Children.Add(_slSpecPower);
        sp.Children.Add(_lblSlabOpacity); sp.Children.Add(_slSlabOpacity);
        sp.Children.Add(_lblLightDir); sp.Children.Add(_slLightAz); sp.Children.Add(_slLightEl);
        sp.Children.Add(_chkGrid);
        sp.Children.Add(Lbl("Trạng thái 5 giai đoạn Graphics Pipeline:", true, 11));
        sp.Children.Add(_pipelineStagesPanel);
        return sp;
    }

    private void RefreshPipelineStagePanel()
    {
        if (_pipelineStagesPanel == null) return;
        _pipelineStagesPanel.Children.Clear();
        foreach (PipelineStageInfo st in DisplayPipeline.GetStages(_renderOpts.Style))
        {
            var tb = new TextBlock
            {
                Text = $"{(st.Active ? "●" : "○")} {st.Stage}: {st.Detail}",
                FontSize = 10.5,
                TextWrapping = TextWrapping.Wrap,
                Foreground = st.Active ? Brushes.DarkGreen : Brushes.Gray,
                Margin = new Thickness(2, 1, 2, 1)
            };
            _pipelineStagesPanel.Children.Add(tb);
        }
    }

    private StackPanel BuildPerfPanel()
    {
        var p = new StackPanel();
        _cbScalePreset = new ComboBox { Margin = new Thickness(2) };
        _cbScalePreset.Items.Add("5.000 cấu kiện (12×12 × 8 tầng · 60k tam giác)");
        _cbScalePreset.Items.Add("10.000 cấu kiện (12×12 × 16 tầng · 120k tam giác)");
        _cbScalePreset.Items.Add("15.000 cấu kiện (12×12 × 24 tầng · 180k tam giác)");
        _cbScalePreset.Items.Add("20.000 cấu kiện (12×12 × 32 tầng · 240k tam giác)");
        _cbScalePreset.SelectedIndex = 0;
        _cbScalePreset.SelectionChanged += (_, _) =>
        {
            _perfPresetElems = (_cbScalePreset.SelectedIndex + 1) * 5000;
            if (_perfMode) LoadMassiveModelAndRender(zoomExtents: true);
        };

        _chkBatch = new CheckBox { Content = "1. Mesh Batching (Gộp lưới theo vật liệu)", IsChecked = true, Margin = new Thickness(2) };
        _chkFreeze = new CheckBox { Content = "2. Freeze() (Đóng băng hình học WPF)", IsChecked = true, Margin = new Thickness(2) };
        _chkFrustum = new CheckBox { Content = "3. Frustum Culling (6 mặt phẳng + Spatial Chunks)", IsChecked = true, Margin = new Thickness(2) };
        void OnOptChanged(object s, RoutedEventArgs e) { if (_perfMode && !_benchRunning) RebuildPerformanceNow(); }
        _chkBatch.Checked += OnOptChanged; _chkBatch.Unchecked += OnOptChanged;
        _chkFreeze.Checked += OnOptChanged; _chkFreeze.Unchecked += OnOptChanged;
        _chkFrustum.Checked += OnOptChanged; _chkFrustum.Unchecked += OnOptChanged;

        _btnAutoOrbit = new ToggleButton { Content = "Auto-Orbit 360°", Padding = new Thickness(8, 3, 8, 3), Margin = new Thickness(2) };
        _btnAutoOrbit.Checked += (_, _) => _autoOrbit = true;
        _btnAutoOrbit.Unchecked += (_, _) => _autoOrbit = false;

        _btnRunBench = Btn("Chạy Benchmark 5 cấu hình", OnRunBenchmarkAsync, "Đo tự động Baseline vs Freeze vs Batching vs Batch+Freeze vs Full");
        _btnExportBenchCsv = Btn("Xuất CSV…", OnExportBenchmarkCsv, "Xuất bảng đo FPS / Build ms / Culled % ra tệp CSV cho báo cáo Chương 3");
        _lblBenchTable = new TextBlock { FontFamily = new FontFamily("Consolas"), FontSize = 10, TextWrapping = TextWrapping.NoWrap, Margin = new Thickness(2) };

        p.Children.Add(Group("Quy mô dữ liệu lớn (Chủ đề E)", _cbScalePreset,
            Row(Btn("Nạp mô hình lớn", (_, _) => LoadMassiveModelAndRender(true)),
                Btn("Zoom cận góc (Test Culling)", (_, _) => ZoomCornerForCulling()))));

        p.Children.Add(Group("Kỹ thuật tối ưu (bật/tắt độc lập)", _chkBatch, _chkFreeze, _chkFrustum,
            Row(_btnAutoOrbit, Btn("Dựng lại đo Build ms", (_, _) => RebuildPerformanceNow()))));

        p.Children.Add(Group("Benchmark tự động & Xuất số liệu",
            Row(_btnRunBench, _btnExportBenchCsv),
            new ScrollViewer { Content = _lblBenchTable, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, MaxHeight = 200 }));
        return p;
    }

    private void SetPerfMode(bool perf)
    {
        _perfMode = perf;
        if (perf) _deformMode = false;
        _pnlModel.Visibility = (!perf && !_deformMode) ? Visibility.Visible : Visibility.Collapsed;
        _pnlDeform.Visibility = _deformMode ? Visibility.Visible : Visibility.Collapsed;
        _pnlPerf.Visibility = perf ? Visibility.Visible : Visibility.Collapsed;
        if (_colPlan != null && _planBox != null && _split1El != null)
        {
            _planBox.Visibility = perf ? Visibility.Collapsed : Visibility.Visible;
            _split1El.Visibility = perf ? Visibility.Collapsed : Visibility.Visible;
            _colPlan.Width = perf ? new GridLength(0) : new GridLength(1, GridUnitType.Star);
            _colPlan.MinWidth = perf ? 0 : 240;
            _colSplit1.Width = perf ? new GridLength(0) : GridLength.Auto;
        }
        if (perf)
        {
            _legend.Visibility = Visibility.Collapsed;
            _scene.DeformGroup.Children.Clear();
            LoadMassiveModelAndRender(zoomExtents: true);
            SetStatus($"Chế độ Hiệu năng (Chủ đề E): mô hình {_perfModel.Elements.Count:N0} cấu kiện. Bật/tắt 3 tối ưu và xoay camera để đo FPS.");
        }
        else
        {
            _autoOrbit = false;
            if (_btnAutoOrbit != null) _btnAutoOrbit.IsChecked = false;
            RefreshAll();
            ZoomExtentsNow();
        }
    }

    private void LoadMassiveModelAndRender(bool zoomExtents)
    {
        var sw = Stopwatch.StartNew();
        _perfModel = _perfPresetElems switch
        {
            <= 5000 => MassiveModelFactory.CreatePreset5k(),
            <= 10000 => MassiveModelFactory.CreatePreset10k(),
            <= 15000 => MassiveModelFactory.CreatePreset15k(),
            _ => MassiveModelFactory.CreatePreset20k()
        };
        sw.Stop();
        if (zoomExtents)
        {
            var (lo, hi) = _perfModel.FullBounds();
            var (w, h) = ViewSize();
            _cam.SetView("3D");
            _cam.ZoomExtents(lo, hi, w / h);
            SyncProjectionButton();
            ApplyCameraNow();
        }
        RebuildPerformanceNow();
        SetStatus($"Đã sinh {_perfModel.Elements.Count:N0} cấu kiện trong {sw.ElapsedMilliseconds} ms (Build 3D: {_scene.LastMetrics.BuildMs:0.0} ms).");
    }

    private void ZoomCornerForCulling()
    {
        if (!_perfMode || _perfModel == null) return;
        _cam.Orthographic = false;
        _cam.Target = new Vec3(6, 5, 4);
        _cam.R = 14;
        _cam.Theta = Math.PI / 4;
        _cam.Phi = 0.2;
        SyncProjectionButton();
        ApplyCameraNow();
        var (w, h) = ViewSize();
        _scene.ApplyFrustumCulling(_cam, w, h);
        UpdateHud();
        SetStatus($"Zoom cận góc (test Frustum Culling): đang loại bỏ {_scene.LastMetrics.CulledPercent:0.0}% cấu kiện ngoài khối nhìn.");
    }

    private void RebuildActiveScene()
    {
        if (_scene == null) return;
        if (_perfMode) RebuildPerformanceNow();
        else ScheduleRefresh();
    }

    private void RebuildPerformanceNow()
    {
        if (_scene == null || _perfModel == null) return;
        var (w, h) = ViewSize();
        _scene.RebuildPerformance(_perfModel, CurrentOptFlags(), _renderOpts, _cam, w, h);
        _overlayTitle.Text = $"Hiệu năng E · {_perfModel.Elements.Count:N0} cấu kiện · {CurrentOptFlags().Label}";
        UpdateHud();
    }

    private void UpdateHud()
    {
        if (_lblHud == null || _scene == null) return;
        var m = _scene.LastMetrics;
        var ic = CultureInfo.InvariantCulture;
        string mode = _deformMode ? "Biến dạng + Contour" : (_perfMode ? CurrentOptFlags().Label : $"Chủ đề B: {_renderOpts.Style}");
        _lblHud.Text =
            $"FPS: {_fps.CurrentFps.ToString("0.0", ic)}  |  Frame: {_fps.AvgFrameMs.ToString("0.0", ic)} ms  |  Build: {m.BuildMs.ToString("0.0", ic)} ms\n" +
            $"Hiện: {m.VisibleElements:N0}/{m.TotalElements:N0} (Culled {m.CulledPercent.ToString("0.0", ic)}%)  |  DrawCalls: {m.DrawCalls:N0}\n" +
            $"Tam giác: {m.TrianglesDrawn:N0}  |  RAM: {_fps.MemoryMb.ToString("0.0", ic)} MB  |  {mode}";
    }

    private async void OnRunBenchmarkAsync(object sender, RoutedEventArgs e)
    {
        if (_benchRunning) return;
        if (_perfModel == null) LoadMassiveModelAndRender(true);
        _benchRunning = true;
        _btnRunBench.IsEnabled = false;
        _benchRows.Clear();
        bool prevAuto = _autoOrbit;
        _autoOrbit = true;
        if (_btnAutoOrbit != null) _btnAutoOrbit.IsChecked = true;

        var configs = new[]
        {
            new OptimizationFlags(false, false, false),
            new OptimizationFlags(false, true,  false),
            new OptimizationFlags(true,  false, false),
            new OptimizationFlags(true,  true,  false),
            new OptimizationFlags(true,  true,  true)
        };

        try
        {
            ZoomCornerForCulling();
            foreach (OptimizationFlags cfg in configs)
            {
                _chkBatch.IsChecked = cfg.UseBatching;
                _chkFreeze.IsChecked = cfg.UseFreeze;
                _chkFrustum.IsChecked = cfg.UseFrustumCulling;
                SetStatus($"Đang đo Benchmark: {cfg.Label} ({_perfModel.Elements.Count:N0} cấu kiện)...");

                var (w, h) = ViewSize();
                SceneRenderMetrics m = _scene.RebuildPerformance(_perfModel, cfg, _renderOpts, _cam, w, h);
                _fps.Reset();
                await Task.Delay(1200);
                var mNow = _scene.LastMetrics;
                _benchRows.Add(new BenchmarkRow(
                    cfg.Label, mNow.TotalElements, mNow.VisibleElements, mNow.CulledPercent,
                    mNow.DrawCalls, mNow.TrianglesDrawn, m.BuildMs, _fps.CurrentFps, _fps.AvgFrameMs, _fps.MemoryMb));
                RenderBenchmarkTable();
            }
            SetStatus($"Hoàn tất Benchmark 5 cấu hình trên {_perfModel.Elements.Count:N0} cấu kiện. Bấm \"Xuất CSV…\" để lưu bảng.");
        }
        finally
        {
            _autoOrbit = prevAuto;
            if (_btnAutoOrbit != null) _btnAutoOrbit.IsChecked = prevAuto;
            _benchRunning = false;
            _btnRunBench.IsEnabled = true;
        }
    }

    private void RenderBenchmarkTable()
    {
        var ic = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.AppendLine("Cấu hình                      | Build(ms) | Calls | Culled |  FPS");
        sb.AppendLine("------------------------------+-----------+-------+--------+------");
        foreach (BenchmarkRow r in _benchRows)
        {
            string name = r.ConfigName.Length > 29 ? r.ConfigName[..29] : r.ConfigName.PadRight(29);
            sb.AppendLine($"{name} | {r.BuildMs.ToString("0.0", ic),9} | {r.DrawCalls,5} | {r.CulledPercent.ToString("0.0", ic),5}% | {r.AvgFps.ToString("0.0", ic),5}");
        }
        _lblBenchTable.Text = sb.ToString().TrimEnd();
    }

    private void OnExportBenchmarkCsv(object sender, RoutedEventArgs e)
    {
        if (_benchRows.Count == 0)
        {
            SetStatus("Hãy bấm \"Chạy Benchmark 5 cấu hình\" trước khi xuất CSV.", true);
            return;
        }
        var dlg = new SaveFileDialog
        {
            Title = "Xuất bảng đo hiệu năng Benchmark (CSV)",
            Filter = "CSV (*.csv)|*.csv",
            FileName = $"Benchmark_Tuyen_{_perfModel?.Elements.Count ?? 0}elem.csv"
        };
        if (dlg.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllText(dlg.FileName, BenchmarkModels.ToCsv(_benchRows), new UTF8Encoding(true));
            SetStatus($"Đã xuất bảng Benchmark CSV ra {Path.GetFileName(dlg.FileName)}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus("Không lưu được CSV: " + ex.Message, true);
        }
    }
}
