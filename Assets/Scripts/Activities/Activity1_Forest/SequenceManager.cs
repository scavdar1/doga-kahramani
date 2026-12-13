using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 1. etkinliğin akışı: bırakma alanları, ara paneller ve defterler sırayla açılır.
/// Her panelde gereken sayıya ulaşılınca (EslesmeOldu) bir sonraki panele geçilir.
/// </summary>
public class SequenceManager : MonoBehaviour
{
    [Header("Aktivite Panelleri (Sırayla)")]
    public List<GameObject> panelSiralamasi = new List<GameObject>();

    [Header("Bitiş/Tebrik Panelleri (Sırayla, isteğe bağlı)")]
    public List<GameObject> bitisPanelleri = new List<GameObject>();

    [Header("Final Ayarları")]
    public GameObject anaAktiviteCanvas;
    public GameObject finalCanvas;
    public GameObject finalDevamButonu;

    [Tooltip("Bir kategori tamamlanınca sonraki adıma geçmeden önce beklenecek süre (son geri bildirim okunabilsin diye)")]
    public float tamamlamaGecikmesi = 1.4f;

    private int aktifPanelIndex = 0;
    private int anlikEslenmeSayisi = 0;
    private bool geciliyor;

    public int AktifPanelIndex => aktifPanelIndex;
    public int AnlikSayi => anlikEslenmeSayisi;
    public GameObject AktifPanel =>
        aktifPanelIndex >= 0 && aktifPanelIndex < panelSiralamasi.Count ? panelSiralamasi[aktifPanelIndex] : null;

    /// <summary>Sayaç ya da panel değiştiğinde tetiklenir.</summary>
    public event Action Degisti;

    void Start()
    {
        for (int i = 0; i < panelSiralamasi.Count; i++)
            if (panelSiralamasi[i] != null) panelSiralamasi[i].SetActive(i == 0);

        foreach (var bitis in bitisPanelleri)
            if (bitis != null) bitis.SetActive(false);

        if (finalDevamButonu != null) finalDevamButonu.SetActive(false);
    }

    public void EslesmeOldu(int gerekenToplamEslesme)
    {
        if (geciliyor) return;
        anlikEslenmeSayisi++;
        Degisti?.Invoke();

        if (anlikEslenmeSayisi < gerekenToplamEslesme) return;

        bool sonPanel = aktifPanelIndex == panelSiralamasi.Count - 1;
        float bekle = gerekenToplamEslesme > 1 ? tamamlamaGecikmesi : 0f;
        StartCoroutine(Ilerle(sonPanel, bekle));
    }

    IEnumerator Ilerle(bool sonPanel, float bekle)
    {
        geciliyor = true;
        if (bekle > 0f) yield return new WaitForSecondsRealtime(bekle);
        geciliyor = false;
        anlikEslenmeSayisi = 0;

        if (sonPanel)
        {
            if (aktifPanelIndex < panelSiralamasi.Count && panelSiralamasi[aktifPanelIndex] != null)
                panelSiralamasi[aktifPanelIndex].SetActive(false);
            FinalButonunuAc();
        }
        else if (aktifPanelIndex < bitisPanelleri.Count && bitisPanelleri[aktifPanelIndex] != null)
            BitisPaneliniAc();
        else
            DevamEt();
        Degisti?.Invoke();
    }

    void BitisPaneliniAc() => bitisPanelleri[aktifPanelIndex].SetActive(true);

    void FinalButonunuAc()
    {
        if (finalDevamButonu != null) finalDevamButonu.SetActive(true);
    }

    public void DevamEt()
    {
        var fm = FindFirstObjectByType<FeedbackManager>();
        if (fm != null) fm.PaneliKapat();

        // Mevcut bitiş panelini kapat (eskiden yanlışlıkla açıyordu)
        if (aktifPanelIndex < bitisPanelleri.Count && bitisPanelleri[aktifPanelIndex] != null)
            bitisPanelleri[aktifPanelIndex].SetActive(false);

        // Mevcut aktivite panelini kapat
        if (aktifPanelIndex < panelSiralamasi.Count && panelSiralamasi[aktifPanelIndex] != null)
            panelSiralamasi[aktifPanelIndex].SetActive(false);

        aktifPanelIndex++;
        anlikEslenmeSayisi = 0;

        if (aktifPanelIndex < panelSiralamasi.Count)
        {
            if (panelSiralamasi[aktifPanelIndex] != null) panelSiralamasi[aktifPanelIndex].SetActive(true);
        }
        else
        {
            FinalGecisiniYap();
        }
        Degisti?.Invoke();
    }

    void FinalGecisiniYap()
    {
        if (anaAktiviteCanvas != null) anaAktiviteCanvas.SetActive(false);
        if (finalCanvas != null) finalCanvas.SetActive(true);
    }
}
