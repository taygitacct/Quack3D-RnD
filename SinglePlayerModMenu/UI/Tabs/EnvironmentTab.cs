using System;
using System.Collections.Generic;
using SinglePlayerModMenu.Core;
using UnityEngine;

namespace SinglePlayerModMenu.UI.Tabs
{
    public class EnvironmentTab
    {
        private readonly ModState _state;
        private readonly MenuTheme _theme;
        private string _newFolderInput = string.Empty;
        private EnvironmentInfo _currentInfo;
        private FolderScanResult _lastScan;
        private Vector2 _scroll;

        public EnvironmentTab(ModState state, MenuTheme theme)
        {
            _state = state;
            _theme = theme;
        }

        public void Draw()
        {
            if (_currentInfo == null)
            {
                _currentInfo = EnvDetector.DetectCurrentProcess();
            }

            _scroll = GUILayout.BeginScrollView(_scroll);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Active Host Process", _theme.SectionStyle);
            if (GUILayout.Button("Refresh", _theme.TabStyle, GUILayout.Width(68f)))
            {
                _currentInfo = EnvDetector.DetectCurrentProcess();
            }
            GUILayout.EndHorizontal();

            GUILayout.Label("Unity: " + _currentInfo.UnityVersion + " (" + _currentInfo.Platform + ")", _theme.LabelStyle);
            GUILayout.Label("Backend: " + _currentInfo.RuntimeBackend, _theme.LabelStyle);
            GUILayout.Label("Input: " + _currentInfo.InputSystem, _theme.LabelStyle);
            GUILayout.Label("BepInEx: " + (_currentInfo.HasBepInEx ? "Detected" : "Not found"), _theme.MutedStyle);

            GUILayout.Space(10f);
            GUILayout.Label("Scan Game Folder(s)", _theme.SectionStyle);
            GUILayout.Label("Enter a local single-player Unity game folder:", _theme.MutedStyle);
            _newFolderInput = GUILayout.TextField(_newFolderInput ?? string.Empty);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Scan Folder", _theme.ButtonStyle))
            {
                _lastScan = GameFolderAnalyzer.ScanFolder(_newFolderInput);
            }
            if (GUILayout.Button("Save Folder", _theme.ButtonStyle))
            {
                string trimmed = (_newFolderInput ?? string.Empty).Trim().Trim('"');
                if (!string.IsNullOrEmpty(trimmed) && !_state.SavedGameFolders.Contains(trimmed))
                {
                    _state.SavedGameFolders.Add(trimmed);
                    Plugin.SaveGameFolders();
                }
            }
            GUILayout.EndHorizontal();

            if (_lastScan != null)
            {
                GUILayout.Space(6f);
                if (!string.IsNullOrEmpty(_lastScan.ErrorMessage))
                {
                    GUILayout.Label("Status: " + _lastScan.ErrorMessage, _theme.MutedStyle);
                }
                else
                {
                    GUILayout.Label("Data: " + _lastScan.DataFolderName, _theme.LabelStyle);
                    GUILayout.Label("Backend: " + _lastScan.RuntimeBackend, _theme.LabelStyle);
                    GUILayout.Label("Unity hint: " + _lastScan.UnityVersionHint, _theme.LabelStyle);
                    GUILayout.Label("Input: " + _lastScan.InputSystem, _theme.LabelStyle);
                    GUILayout.Label("BepInEx: " + (_lastScan.HasBepInEx ? "Installed" : "Missing"), _theme.MutedStyle);
                    if (!string.IsNullOrEmpty(_lastScan.CsprojSnippet))
                    {
                        GUILayout.Space(4f);
                        GUILayout.Label(".csproj paths (copy):", _theme.MutedStyle);
                        GUILayout.TextArea(_lastScan.CsprojSnippet);
                    }
                }
            }

            if (_state.SavedGameFolders.Count > 0)
            {
                GUILayout.Space(10f);
                GUILayout.Label("Saved Folders", _theme.SectionStyle);
                List<string> toRemove = null;
                for (int i = 0; i < _state.SavedGameFolders.Count; i++)
                {
                    string folder = _state.SavedGameFolders[i];
                    GUILayout.BeginHorizontal();
                    if (GUILayout.Button("Scan", _theme.TabStyle, GUILayout.Width(52f)))
                    {
                        _newFolderInput = folder;
                        _lastScan = GameFolderAnalyzer.ScanFolder(folder);
                    }
                    GUILayout.Label(folder, _theme.MutedStyle);
                    if (GUILayout.Button("X", _theme.TabStyle, GUILayout.Width(28f)))
                    {
                        if (toRemove == null) toRemove = new List<string>();
                        toRemove.Add(folder);
                    }
                    GUILayout.EndHorizontal();
                }
                if (toRemove != null)
                {
                    for (int i = 0; i < toRemove.Count; i++)
                    {
                        _state.SavedGameFolders.Remove(toRemove[i]);
                    }
                    Plugin.SaveGameFolders();
                }
            }

            GUILayout.EndScrollView();
        }
    }
}
