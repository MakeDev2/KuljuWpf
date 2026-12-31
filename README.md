# Kulju – Työtehtävien ja kulujen seuranta

Windows-työpöytäsovellus kuljetustöiden ajan, kulujen ja kannattavuuden seurantaan. Rakennettu C#:lla ja WPF:llä.

Tila: kehityksessä. Työn kirjaus, muokkaus, kalenteri ja laskelmat toimivat. Töiden poisto ja tietojen tallennus ovat työn alla.

## Kuvakaappaukset

Huom: kuvakaappaukset on otettu koneella, jonka alueasetukset ovat englanniksi, joten päivämäärät ja desimaalit näkyvät amerikkalaisessa muodossa (12/30/2026 ja 2.16). Suomeksi asetetulla koneella ne näkyvät suomalaisessa muodossa.




## Työt: uuden työn kirjaus ja työlista, josta valitaan muokattava työ.

![Työt](docs/tyot.png)




## Työn siirto: tietojen täydennys, muokkaus ja valmiiksi tulleen työn siirto kalenteriin.

![Työn siirto](docs/tyon-siirto.png)




## Kalenteri: näyttää valitun päivämäärän valmiit työt.

![Kalenteri](docs/kalenteri.png)




## Työn yhteenveto: työn tiedot ja kannattavuuslaskelmat.

![Työn yhteenveto](docs/tyon-yhteenveto.png)



## Ominaisuudet


### Valmiina

Työn kirjaus: päivämäärä, työn nimi, rekisteritunnus, kuljettaja, veloitettu summa, arvioitu ja toteutunut aika, kilometrit, polttoaine, polttoaineen hinta, muut kulut ja muistiinpanot. Vain tarvittavat kentät täytetään, ja loput voi lisätä myöhemmin.
Muokkaus: työn tiedot aukeavat omaan ikkunaan. Kentät ovat lukittuina, kunnes painetaan Muokkaa, mikä estää vahinkomuutokset.
Siirto kalenteriin: valmis työ siirretään kalenteriin. Siirto vaatii, että toteutunut aika on merkitty.
Kalenteri: näyttää valitun päivän siirretyt työt. Työn voi avata yhteenvetoon tuplaklikkaamalla.
Kannattavuuslaskelmat: polttoainekulut (litrat × hinta), kulut yhteensä ja voitto ennen veroja
Syötteiden tarkistus: virheellinen syöte ei kaada ohjelmaa, ja desimaaleissa käy sekä pilkku että piste.


### Työn alla

Poistonappi töille
Kuukauden työt ja niiden luvut (tulot, kulut ja voitto)
Kuljettajien tuntipalkat laskelmiin
Tietojen tallennus tiedostoon
Visuaalien viimeistely
testaaminen ja parantelu
Julkaisu .exe-tiedostona


## Tekniikat
C# / .NET
WPF (XAML)
Visual Studio


## Rakenne

ValmisTyo.cs: työn tiedot ja laskumetodit (polttoainekulut, kulut yhteensä ja voitto)
Pilkkupiste.cs: syötteiden muunnos luvuiksi (pilkku ja piste)
MainWindow: Työt- ja Kalenteri-sivut
Window1: työn tiedot ja muokkaus
Window2: työn yhteenveto ja laskelmat


## Tietoturva ja yksityisyys

Sovellus on suunniteltu toimimaan kokonaan paikallisesti: se ei käytä verkkoyhteyttä, ei lähetä tietoja minnekään eikä lue muita koneen tiedostoja.

## Käynnistys

Kloonaa repo
Avaa KuljuWpf.slnx Visual Studiossa (asennuksessa pitää olla valittuna *.NET desktop development*)
Käynnistä ▶-napista


# Miksi aloitin tämän projektin?

Kouluni kurssilla "ohjelmoinnin perusteet" harjoiteltiin c#-ohjelmointikieltä, joten koin tarpeelliseksi toteuttaa c#-kielisen projektin. Tein sovelluksen visuaalisen suunnittelun itse ja käytin tekoälyä (Claude) opettajana ja sparraajana, joka kysyi kysymyksiä ja antoi vihjeitä. Itse tein päätökset
ja kirjoitin suurimman osan koodista. Aloitin alunperin lyhyellä konsoliharjoituksella
ja siirryin sitten WPF:ään.


# Mitä olen oppinut tästä projektista?

Visual Studion käyttö.
WPF-käyttöliittymän rakentaminen: Grid ja sen Columnit, StackPanel, ScrollViewer, TextBox ja TextBlock.
Tapahtumat ja metodit napeille, sekä omat metodit, jotka palauttavat arvon.
Luokkien merkityksen ja toimintaa.
