
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace trafic_light_Project
{
    public partial class ctrlTraficLight : UserControl
    {
        public enum LightEnum { Red = 0, Orange = 1, Green = 2 }

        private LightEnum _CurrentLight = LightEnum.Red;


        public class TraficLightEventArgs : EventArgs
        {
            public LightEnum CurrentLight { get; }
            public int LightDuration { get; }

            public TraficLightEventArgs(LightEnum CurrentLight, int LightDuration)
            {
                this.CurrentLight = CurrentLight;
                this.LightDuration = LightDuration;
            }
        }

        // Red Light Events
        public event EventHandler<TraficLightEventArgs> RedLightOn;

        public void RaiseRedLightOn()
        {
            RaiseRedLightOn(new TraficLightEventArgs(LightEnum.Red, _RedTime));
        }

        protected virtual void RaiseRedLightOn(TraficLightEventArgs e)
        {
            RedLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> RedLightOff;

        public void RaiseRedLightOff()
        {
            RaiseRedLightOff(new TraficLightEventArgs(LightEnum.Red, _RedTime));
        }

        protected virtual void RaiseRedLightOff(TraficLightEventArgs e)
        {
            RedLightOff?.Invoke(this, e);
        }

        // Orange Light Events
        public event EventHandler<TraficLightEventArgs> OrangeLightOn;

        public void RaiseOrangeLightOn()
        {
            RaiseOrangeLightOn(new TraficLightEventArgs(LightEnum.Orange, _OrangeTime));
        }

        protected virtual void RaiseOrangeLightOn(TraficLightEventArgs e)
        {
            OrangeLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> OrangeLightOff;

        public void RaiseOrangeLightOff()
        {
            RaiseOrangeLightOff(new TraficLightEventArgs(LightEnum.Orange, _OrangeTime));
        }

        protected virtual void RaiseOrangeLightOff(TraficLightEventArgs e)
        {
            OrangeLightOff?.Invoke(this, e);
        }

        // Green Light Events
        public event EventHandler<TraficLightEventArgs> GreenLightOn;

        public void RaiseGreenLightOn()
        {
            RaiseGreenLightOn(new TraficLightEventArgs(LightEnum.Green, _GreenTime));
        }

        protected virtual void RaiseGreenLightOn(TraficLightEventArgs e)
        {
            GreenLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> GreenLightOff;

        public void RaiseGreenLightOff()
        {
            RaiseGreenLightOff(new TraficLightEventArgs(LightEnum.Green, _GreenTime));
        }

        protected virtual void RaiseGreenLightOff(TraficLightEventArgs e)
        {
            GreenLightOff?.Invoke(this, e);
        }

        // Current Light Property
        [DefaultValue(LightEnum.Red)]
        public LightEnum CurrentLight
        {
            get
            {
                return _CurrentLight;
            }
            set
            {
                _CurrentLight = value;

                switch (_CurrentLight)
                {
                    case LightEnum.Red:
                        pbLight.Image = Properties.Resources.Red;
                        lblCountDown.ForeColor = Color.Red;
                        break;

                    case LightEnum.Orange:
                        pbLight.Image = Properties.Resources.Orange;
                        lblCountDown.ForeColor = Color.Orange;
                        break;

                    case LightEnum.Green:
                        pbLight.Image = Properties.Resources.Green;
                        lblCountDown.ForeColor = Color.Green;
                        break;

                    default:
                        pbLight.Image = Properties.Resources.Red;
                        lblCountDown.ForeColor = Color.Red;
                        break;
                }
            }
        }

        // Light Durations
        private int _RedTime = 10;
        private int _OrangeTime = 3;
        private int _GreenTime = 10;

        private int _CurrentCountDownValue;

        [DefaultValue(10)]
        public int RedTime
        {
            get { return _RedTime; }
            set { _RedTime = value; }
        }

        [DefaultValue(3)]
        public int OrangeTime
        {
            get { return _OrangeTime; }
            set { _OrangeTime = value; }
        }

        [DefaultValue(10)]
        public int GreenTime
        {
            get { return _GreenTime; }
            set { _GreenTime = value; }
        }

        // Get Current Light Duration
        public int GetCurrentTime()
        {
            switch (_CurrentLight)
            {
                case LightEnum.Orange:
                    return OrangeTime;

                case LightEnum.Green:
                    return GreenTime;

                case LightEnum.Red:
                    return RedTime;

                default:
                    return RedTime;
            }
        }

        // Start and Stop
        public void Start()
        {
            _CurrentCountDownValue = GetCurrentTime();
            LightTimer.Start();
        }

        public void Stop()
        {
            LightTimer.Stop();
        }

        public ctrlTraficLight()
        {
            InitializeComponent();
        }

        // Timer Tick
        private void LightTimer_Tick(object sender, EventArgs e)
        {
            lblCountDown.Text = _CurrentCountDownValue.ToString();

            if (_CurrentCountDownValue == 0)
            {
                _ChangeLight();
            }
            else
            {
                --_CurrentCountDownValue;
            }
        }

        private LightEnum _LightAfterOrangeGreenOrRed;

        // Change Light Logic
        private void _ChangeLight()
        {
            switch (_CurrentLight)
            {
                case LightEnum.Red:

                    _LightAfterOrangeGreenOrRed = LightEnum.Green;

                    RaiseRedLightOff();
                    CurrentLight = LightEnum.Orange;

                    _CurrentCountDownValue = OrangeTime;
                    lblCountDown.Text = _CurrentCountDownValue.ToString();

                    RaiseOrangeLightOn();

                    break;

                case LightEnum.Orange:

                    RaiseOrangeLightOff();

                    if (_LightAfterOrangeGreenOrRed == LightEnum.Green)
                    {
                        CurrentLight = LightEnum.Green;

                        _CurrentCountDownValue = GreenTime;
                        lblCountDown.Text = _CurrentCountDownValue.ToString();

                        RaiseGreenLightOn();
                    }
                    else
                    {
                        CurrentLight = LightEnum.Red;

                        _CurrentCountDownValue = RedTime;
                        lblCountDown.Text = _CurrentCountDownValue.ToString();

                        RaiseRedLightOn();
                    }

                    break;

                case LightEnum.Green:

                    _LightAfterOrangeGreenOrRed = LightEnum.Red;

                    RaiseGreenLightOff();
                    CurrentLight = LightEnum.Orange;

                    _CurrentCountDownValue = OrangeTime;
                    lblCountDown.Text = _CurrentCountDownValue.ToString();

                    RaiseOrangeLightOn();

                    break;

                default:

                    CurrentLight = LightEnum.Red;
                    break;
            }
        }
    }
}
