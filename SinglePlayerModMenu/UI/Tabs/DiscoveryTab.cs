using System;
using System.Collections.Generic;
using SinglePlayerModMenu.Core;
using UnityEngine;

namespace SinglePlayerModMenu.UI.Tabs
{
    public class DiscoveryTab
    {
        private readonly ModState _state;
        private readonly MenuTheme _theme;

        private Vector2 _scroll;
        private int _selectedComponentIndex;
        private List<MonoBehaviour> _components = new List<MonoBehaviour>();
        private List<DiscoveredVariable> _variables = new List<DiscoveredVariable>();
        private List<DiscoveredTrigger> _triggers = new List<DiscoveredTrigger>();
        private ParticleSystem[] _particles = new ParticleSystem[0];
        private Animator[] _animators = new Animator[0];
        private AudioSource[] _audioSources = new AudioSource[0];
        private string _search = string.Empty;
        private string _lastMessage = string.Empty;

        public DiscoveryTab(ModState state, MenuTheme theme)
        {
            _state = state;
            _theme = theme;
        }

        public void RefreshComponents()
        {
            _components = SceneDiscovery.GetPlayerComponents();
            if (_selectedComponentIndex >= _components.Count)
            {
                _selectedComponentIndex = 0;
            }
            if (_components.Count > 0)
            {
                MonoBehaviour selected = _components[_selectedComponentIndex];
                _variables = SceneDiscovery.GetEditableVariables(selected);
                _triggers = SceneDiscovery.GetSafeTriggers(selected);
            }
            else
            {
                _variables.Clear();
                _triggers.Clear();
            }
        }

        public void RefreshEffects()
        {
            _particles = SceneDiscovery.FindParticleEffects(25);
            _animators = SceneDiscovery.FindAnimators(20);
            _audioSources = SceneDiscovery.FindAudioSources(20);
        }

        public void DrawOptions()
        {
            _scroll = GUILayout.BeginScrollView(_scroll);

            GUILayout.Label("Render & Fog Options", _theme.SectionStyle);
            RenderSettings.fog = GUILayout.Toggle(RenderSettings.fog, " Fog Enabled");
            GUILayout.Label(string.Format("Fog Density: {0:F4}", RenderSettings.fogDensity), _theme.LabelStyle);
            RenderSettings.fogDensity = GUILayout.HorizontalSlider(RenderSettings.fogDensity, 0f, 0.1f);

            GUILayout.Label(string.Format("Ambient Intensity: {0:F2}", RenderSettings.ambientIntensity), _theme.LabelStyle);
            RenderSettings.ambientIntensity = GUILayout.HorizontalSlider(RenderSettings.ambientIntensity, 0f, 3f);

            GUILayout.Label(string.Format("Shadow Distance: {0:F0}m", QualitySettings.shadowDistance), _theme.LabelStyle);
            QualitySettings.shadowDistance = GUILayout.HorizontalSlider(QualitySettings.shadowDistance, 0f, 250f);

            GUILayout.Space(10f);
            GUILayout.Label("Audio & Frame Options", _theme.SectionStyle);
            GUILayout.Label(string.Format("Master Volume: {0:F0}%", AudioListener.volume * 100f), _theme.LabelStyle);
            AudioListener.volume = GUILayout.HorizontalSlider(AudioListener.volume, 0f, 1f);

            bool vsyncOn = QualitySettings.vSyncCount > 0;
            bool nextVsync = GUILayout.Toggle(vsyncOn, " VSync Enabled");
            if (nextVsync != vsyncOn)
            {
                QualitySettings.vSyncCount = nextVsync ? 1 : 0;
            }

            GUILayout.Label("Target FPS: " + (Application.targetFrameRate <= 0 ? "Unlimited" : Application.targetFrameRate.ToString()), _theme.LabelStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("30", _theme.ButtonStyle)) Application.targetFrameRate = 30;
            if (GUILayout.Button("60", _theme.ButtonStyle)) Application.targetFrameRate = 60;
            if (GUILayout.Button("120", _theme.ButtonStyle)) Application.targetFrameRate = 120;
            if (GUILayout.Button("Uncap", _theme.ButtonStyle)) Application.targetFrameRate = -1;
            GUILayout.EndHorizontal();

            GUILayout.EndScrollView();
        }

        public void DrawEffects()
        {
            if (GUILayout.Button("Scan Scene Effects", _theme.ButtonStyle))
            {
                RefreshEffects();
            }

            _scroll = GUILayout.BeginScrollView(_scroll);

            GUILayout.Label(string.Format("Particles ({0})", _particles.Length), _theme.SectionStyle);
            for (int i = 0; i < _particles.Length; i++)
            {
                ParticleSystem ps = _particles[i];
                if (ps == null) continue;
                GUILayout.BeginHorizontal();
                GUILayout.Label(ps.name, _theme.MutedStyle);
                if (GUILayout.Button("Play", _theme.TabStyle, GUILayout.Width(48f))) ps.Play();
                if (GUILayout.Button("Stop", _theme.TabStyle, GUILayout.Width(48f))) ps.Stop();
                GUILayout.EndHorizontal();
            }

            GUILayout.Space(8f);
            GUILayout.Label(string.Format("Animators ({0})", _animators.Length), _theme.SectionStyle);
            for (int i = 0; i < _animators.Length; i++)
            {
                Animator anim = _animators[i];
                if (anim == null) continue;
                GUILayout.Label(string.Format("{0} (speed {1:F2}x)", anim.name, anim.speed), _theme.MutedStyle);
                anim.speed = GUILayout.HorizontalSlider(anim.speed, 0f, 3f);
            }

            GUILayout.Space(8f);
            GUILayout.Label(string.Format("Audio Sources ({0})", _audioSources.Length), _theme.SectionStyle);
            for (int i = 0; i < _audioSources.Length; i++)
            {
                AudioSource src = _audioSources[i];
                if (src == null) continue;
                GUILayout.BeginHorizontal();
                GUILayout.Label(src.name, _theme.MutedStyle);
                if (GUILayout.Button(src.mute ? "Unmute" : "Mute", _theme.TabStyle, GUILayout.Width(60f))) src.mute = !src.mute;
                if (GUILayout.Button("Play", _theme.TabStyle, GUILayout.Width(48f))) src.Play();
                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();
        }

        public void DrawVariables()
        {
            if (DrawComponentPicker())
            {
                _search = GUILayout.TextField(_search ?? string.Empty);
                _scroll = GUILayout.BeginScrollView(_scroll);
                MonoBehaviour target = _components[_selectedComponentIndex];

                for (int i = 0; i < _variables.Count; i++)
                {
                    DiscoveredVariable v = _variables[i];
                    if (!string.IsNullOrEmpty(_search) && v.Name.IndexOf(_search, StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        continue;
                    }

                    object val = v.GetValue(target);
                    if (v.ValueType == typeof(bool))
                    {
                        bool b = val is bool && (bool)val;
                        bool next = GUILayout.Toggle(b, " " + v.Name);
                        if (next != b) v.SetValue(target, next);
                    }
                    else if (v.ValueType == typeof(float))
                    {
                        float f = val is float ? (float)val : 0f;
                        GUILayout.BeginHorizontal();
                        GUILayout.Label(v.Name, _theme.MutedStyle, GUILayout.Width(145f));
                        string edited = GUILayout.TextField(f.ToString("F2"));
                        float parsed;
                        if (float.TryParse(edited, out parsed) && Math.Abs(parsed - f) > 0.0001f)
                        {
                            v.SetValue(target, parsed);
                        }
                        GUILayout.EndHorizontal();
                    }
                    else if (v.ValueType == typeof(int))
                    {
                        int n = val is int ? (int)val : 0;
                        GUILayout.BeginHorizontal();
                        GUILayout.Label(v.Name, _theme.MutedStyle, GUILayout.Width(145f));
                        string edited = GUILayout.TextField(n.ToString());
                        int parsed;
                        if (int.TryParse(edited, out parsed) && parsed != n)
                        {
                            v.SetValue(target, parsed);
                        }
                        GUILayout.EndHorizontal();
                    }
                    else if (v.ValueType == typeof(string))
                    {
                        string s = val as string ?? string.Empty;
                        GUILayout.BeginHorizontal();
                        GUILayout.Label(v.Name, _theme.MutedStyle, GUILayout.Width(145f));
                        string edited = GUILayout.TextField(s);
                        if (edited != s) v.SetValue(target, edited);
                        GUILayout.EndHorizontal();
                    }
                }
                GUILayout.EndScrollView();
            }
        }

        public void DrawTriggers()
        {
            if (DrawComponentPicker())
            {
                _scroll = GUILayout.BeginScrollView(_scroll);
                MonoBehaviour target = _components[_selectedComponentIndex];

                if (_triggers.Count == 0)
                {
                    GUILayout.Label("No parameterless public trigger methods found.", _theme.MutedStyle);
                }

                for (int i = 0; i < _triggers.Count; i++)
                {
                    DiscoveredTrigger tr = _triggers[i];
                    if (GUILayout.Button("Invoke " + tr.Name + "()", _theme.ButtonStyle))
                    {
                        try
                        {
                            tr.Method.Invoke(target, null);
                            _lastMessage = "Invoked " + tr.Name + "()";
                        }
                        catch (Exception ex)
                        {
                            _lastMessage = "Error: " + ex.Message;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(_lastMessage))
                {
                    GUILayout.Space(6f);
                    GUILayout.Label(_lastMessage, _theme.MutedStyle);
                }
                GUILayout.EndScrollView();
            }
        }

        private bool DrawComponentPicker()
        {
            if (GUILayout.Button("Refresh Player Components", _theme.ButtonStyle))
            {
                GameRefs.Refresh();
                RefreshComponents();
            }

            if (_components.Count == 0)
            {
                GUILayout.Label("No MonoBehaviours found on object tagged \"Player\".", _theme.MutedStyle);
                return false;
            }

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("<", _theme.TabStyle, GUILayout.Width(30f)))
            {
                _selectedComponentIndex = (_selectedComponentIndex - 1 + _components.Count) % _components.Count;
                RefreshComponents();
            }
            GUILayout.Label(_components[_selectedComponentIndex].GetType().Name, _theme.HeaderStyle);
            if (GUILayout.Button(">", _theme.TabStyle, GUILayout.Width(30f)))
            {
                _selectedComponentIndex = (_selectedComponentIndex + 1) % _components.Count;
                RefreshComponents();
            }
            GUILayout.EndHorizontal();
            return true;
        }
    }
}
