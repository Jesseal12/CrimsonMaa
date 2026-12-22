using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuUIController : MonoBehaviour
{
    [SerializeField] private ScenePathSo _gameplaySceneSo;
    [SerializeField] private PanelRenderer _panelRenderer;
    [SerializeField] private AudioVolumeController _audio;

    private VisualElement _mainMenu, settingsMenu;
    private Button _play, _settings, _quit, _back;
    private Slider _volumeSlider;
    private Toggle _soundToggle;
    private Label _volumeValue;


    private void OnEnable()
    {
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDisable()
    {
        if(_panelRenderer!=null) _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        UnSubscribe();
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        UnSubscribe();
        
        _mainMenu = root.Q<VisualElement>("Menu");
        settingsMenu = root.Q<VisualElement>("SettingContainer");
        _play = root.Q<Button>("PlayButton");
        _settings = root.Q<Button>("SettingsButton");
        _quit = root.Q<Button>("QuitButton");
        _back = root.Q<Button>("BackButton");
        _volumeSlider = root.Q<Slider>("VolumeSlider");
        _soundToggle = root.Q<Toggle>("SoundToggle");
        _volumeValue = root.Q<Label>("VolumeValue");
        // we subscribe to different buttons
        _play.clicked += Play;
        _settings.clicked += Settings;
        _quit.clicked += Quit;
        _back.clicked += Back;
        _volumeSlider.RegisterValueChangedCallback(OnVolumeChanged);
        _soundToggle.RegisterValueChangedCallback(OnSoundChanged);

        UpdateSettings();
        _mainMenu.style.display = DisplayStyle.Flex;
        settingsMenu.style.display = DisplayStyle.None;
    }


    private void Start()
    {
        ApplyAudio();
    }
    private void UnSubscribe()
    {
        if(_play!=null) _play.clicked -= Play;
        if (_settings!=null) _settings.clicked -= Settings;
        if(_quit!=null) _quit.clicked -= Quit;
        if(_back!=null) _back.clicked -= Back;
        if (_volumeSlider != null)  _volumeSlider.UnregisterValueChangedCallback(OnVolumeChanged);
        if (_soundToggle != null) _soundToggle.UnregisterValueChangedCallback(OnSoundChanged);

    }
    private void OnVolumeChanged(ChangeEvent<float>evt)
    {
       GameSettingsStorage.current.masterVolume = evt.newValue;
        SetVolumeLabel();
        ApplyAudio();
    }


    private void SetVolumeLabel()
    {

        float volume = GameSettingsStorage.current.masterVolume;
        float db = 20f * Mathf.Log10(Mathf.Max(volume, 0.0001f));
        _volumeValue.text = $"{db:0.0} dB";



    }

    private void ApplyAudio()
    {
        GameSettings data = GameSettingsStorage.current;
        _audio.Apply(data.masterVolume, data.soundEnabled);

    }
    private void UpdateSettings()
    {

        GameSettings data = GameSettingsStorage.current;
        _volumeSlider.SetValueWithoutNotify(data.masterVolume);
        _soundToggle.SetValueWithoutNotify(data.soundEnabled);
        _volumeSlider.SetEnabled(data.soundEnabled);
        SetVolumeLabel();

    }

    private void OnSoundChanged(ChangeEvent<bool> evt)
    {
        GameSettingsStorage.current.soundEnabled = evt.newValue;
        _volumeSlider.SetEnabled(evt.newValue);
        ApplyAudio();
    }
   


    private void Play()
    {
        // SceneManager.LoadScene(_gameplaySceneSo.ToString());
        SceneManager.LoadScene(1);
    }

    private void Quit() => Application.Quit();


    private void Settings()
    {

        _mainMenu.style.display = DisplayStyle.None;
        settingsMenu.style.display = DisplayStyle.Flex;


    }

    private void Back()
    {
        GameSettingsStorage.Save();
        _mainMenu.style.display = DisplayStyle.Flex;
        settingsMenu.style.display = DisplayStyle.None;

    }

    public static class AppCOnstants
    {

        public static class Class1
        {

            public const string MenuContent = "Menu";
        }

        public static class Class2
        {

        }
    }
  


}
