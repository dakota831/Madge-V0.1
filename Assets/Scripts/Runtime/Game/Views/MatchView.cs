using UnityEngine;
using UnityEngine.UIElements;

namespace Unity.Template.Multiplayer.NGO.Runtime
{
    internal class MatchView : View<GameApplication>
    {
        Button m_WinButton;
        Label m_TimerLabel;
        VisualElement m_Root;

        void OnEnable()
        {
            var uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null)
            {
                Debug.LogWarning("MatchView: UIDocument component not found");
                return;
            }

            m_Root = uiDocument.rootVisualElement;
            if (m_Root == null)
            {
                Debug.LogWarning("MatchView: rootVisualElement is null");
                return;
            }

            m_WinButton = m_Root.Q<Button>("winButton");
            if (m_WinButton != null)
            {
                m_WinButton.RegisterCallback<ClickEvent>(OnClickWin);
            }
            else
            {
                Debug.LogWarning("MatchView: winButton not found in UI");
            }

            m_TimerLabel = m_Root.Query<Label>("timerLabel");
            if (m_TimerLabel == null)
            {
                Debug.LogWarning("MatchView: timerLabel not found in UI");
            }
        }

        void OnDisable()
        {
            if (m_WinButton != null)
            {
                m_WinButton.UnregisterCallback<ClickEvent>(OnClickWin);
            }
        }

        internal void OnCountdownChanged(uint newValue)
        {
            if (m_TimerLabel != null)
            {
                // Format for 5-minute timer (MM:SS)
                uint minutes = newValue / 60;
                uint seconds = newValue % 60;
                m_TimerLabel.text = string.Format("{0:D2}:{1:D2}", minutes, seconds);
            }
        }

        void OnClickWin(ClickEvent evt)
        {
            Broadcast(new WinButtonClickedEvent());
        }
    }
}
