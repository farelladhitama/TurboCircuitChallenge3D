using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance;

    [Header("Joystick / Steering Wheel")]
    public FixedJoystick joystick;
    public GameObject joystickUIObject; // Masukkan GameObject UI Joystick/Stir di sini agar bisa otomatis sembunyi/muncul

    [Header("Tap-Tap Buttons UI")]
    public GameObject tapButtonsUIObject; // Masukkan GameObject UI Tombol Kanan-Kiri di sini
    public float buttonResponseSpeed = 5f; // Kecepatan respon belok saat tombol ditap (biar smooth)

    [Header("Gyro Settings")]
    public float gyroSensitivity = 2f; // Sensitivitas kemiringan HP
    public float gyroDeadzone = 0.05f; // Batas toleransi getaran tangan

    [Header("Input Value (Read Only)")]
    public float steerInput;
    public float gasInput;
    public float brakeInput;

    // Variabel internal untuk mencatat status tipe kontrol dan tombol tap
    private int tipeKontrolAktif = 0; // 0 = Joystick/Stir, 1 = Tap Buttons, 2 = Gyro
    private float tapLeftValue = 0f;
    private float tapRightValue = 0f;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // 1. Ambil pilihan kontroler dari PlayerPrefs yang disimpan dari Menu Settings kemarin
        // Jika belum ada data (pertama kali main), otomatis pakai mode 0 (Joystick/Stir)
        tipeKontrolAktif = PlayerPrefs.GetInt("TipeKontrol", 0);

        // 2. Otomatis atur visibilitas UI di layar berdasarkan tipe kontrol yang aktif
        ApplyUIBasedOnControl();
    }

    void Update()
    {
        // Jalankan logika kemudi sesuai dengan tipe kontroler yang sedang aktif
        switch (tipeKontrolAktif)
        {
            case 0: // MODE: JOYSTICK / STEERING WHEEL
                if (joystick != null)
                {
                    steerInput = joystick.Horizontal;
                }
                break;

            case 1: // MODE: TAP-TAP BUTTONS (KANAN / KIRI)
                // Gabungkan nilai tombol kiri (-1) dan kanan (1)
                float targetSteer = tapLeftValue + tapRightValue;
                // Interpolasi halus (Lerp/MoveTowards) agar setir mobil tidak patah-patah saat dipencet
                steerInput = Mathf.MoveTowards(steerInput, targetSteer, buttonResponseSpeed * Time.deltaTime);
                break;

            case 2: // MODE: GYRO / ACCELEROMETER (KEMIRINGAN HP)
                // Membaca sumbu X akselerometer perangkat mobile
                float gyroX = Input.acceleration.x * gyroSensitivity;

                // Jika kemiringan sangat kecil (di bawah deadzone), anggap lurus biar mobil tidak belok-belok sendiri
                if (Mathf.Abs(gyroX) < gyroDeadzone) gyroX = 0f;

                // Batasi nilai maksimal kemudi agar tetap berada di rentang -1 sampai 1
                steerInput = Mathf.Clamp(gyroX, -1f, 1f);
                break;
        }
    }

    // --- FUNGSI OTOMATISASI UI (SHOW / HIDE KONTROLER) ---
    void ApplyUIBasedOnControl()
    {
        // Jika kamu memasukkan objek UI ke Inspector, script ini akan otomatis menyembunyikan/memunculkannya
        if (joystickUIObject != null)
        {
            joystickUIObject.SetActive(tipeKontrolAktif == 0);
        }

        if (tapButtonsUIObject != null)
        {
            tapButtonsUIObject.SetActive(tipeKontrolAktif == 1);
        }

        // Catatan: Untuk mode Gyro (2), kedua UI kemudi di atas otomatis akan disembunyikan karena kamu menyetir pakai HP langsung!
    }


    // --- TOMBOL BARU: TAP-TAP BUTTONS (Fungsi Baru untuk di-Assign ke Event Trigger) ---

    // Tombol Kiri
    public void LeftButtonDown()
    {
        tapLeftValue = -1f;
    }

    public void LeftButtonUp()
    {
        tapLeftValue = 0f;
    }

    // Tombol Kanan
    public void RightButtonDown()
    {
        tapRightValue = 1f;
    }

    public void RightButtonUp()
    {
        tapRightValue = 0f;
    }


    // --- TOMBOL LAMA: GAS & REM (Tetap sama, dipakai di semua tipe kontroler) ---

    // GAS BUTTON
    public void GasDown()
    {
        gasInput = 1;
    }

    public void GasUp()
    {
        gasInput = 0;
    }

    // BRAKE BUTTON
    public void BrakeDown()
    {
        brakeInput = 1;
    }

    public void BrakeUp()
    {
        brakeInput = 0;
    }


    // --- GETTER FUNCTIONS (Tetap sama, dibaca oleh script car controller-mu) ---

    public float GetSteer()
    {
        return steerInput;
    }

    public float GetGas()
    {
        return gasInput;
    }

    public float GetBrake()
    {
        return brakeInput;
    }
}