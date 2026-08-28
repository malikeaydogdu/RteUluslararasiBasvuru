<template>
  <div class="wizard-wrapper">
    <div v-if="toast.show" :class="['toast-notification', toast.type]">
      {{ toast.message }}
    </div>

    <div class="wizard-tabs">
      <button
        v-for="(tab, index) in tabs"
        :key="index"
        :class="{ active: currentStep === index + 1 }"
        @click="currentStep = index + 1"
      >
        {{ tab }}
      </button>
    </div>

    <div class="wizard-card">
      <!-- 1. KİŞİSEL BİLGİLER -->
      <div v-if="currentStep === 1" class="form-step">
        <div class="form-grid-with-photo">
          <div class="inputs-side">
            <div class="form-row">
              <div class="input-field"><label>TC Kimlik No *</label><input type="text" v-model="form.tc" /></div>
              <div class="input-field"><label>Pasaport No / YU Kimlik No *</label><input type="text" v-model="form.pasaport" /></div>
              <div class="input-field"><label>Ad *</label><input type="text" v-model="form.ad" /></div>
              <div class="input-field"><label>Soyad *</label><input type="text" v-model="form.soyad" /></div>
            </div>
            <div class="form-row">
              <div class="input-field"><label>E-Posta *</label><input type="email" v-model="form.eposta" /></div>
              <div class="input-field">
                <label>Uyruk *</label>
                <select v-model="form.uyruk">
                  <option value="">Ülke Seçiniz</option>
                  <option v-for="c in countries" :key="c.isoCode" :value="c.name">{{ c.name }}</option>
                </select>
              </div>
              <div class="input-field">
                <label>İkinci Uyruk (Varsa)</label>
                <select v-model="form.ikinciUyruk">
                  <option value="">Ülke Seçiniz</option>
                  <option v-for="c in countries" :key="c.isoCode" :value="c.name">{{ c.name }}</option>
                </select>
              </div>
              <div class="input-field">
                <label>Cinsiyet *</label>
                <select v-model="form.cinsiyet">
                  <option value="">Seçiniz</option>
                  <option>Kadın</option>
                  <option>Erkek</option>
                </select>
              </div>
            </div>
            <div class="form-row">
              <div class="input-field"><label>Ana Adı *</label><input type="text" v-model="form.anaAdi" /></div>
              <div class="input-field"><label>Baba Adı *</label><input type="text" v-model="form.babaAdi" /></div>
              <div class="input-field"><label>Doğum Yeri *</label><input type="text" v-model="form.dogumYeri" /></div>
              <div class="input-field"><label>Doğum Tarihi *</label><input type="date" v-model="form.dogumTarihi" :max="bugun" /></div>
            </div>
            <div class="form-row">
              <div class="input-field"><label>Mavi Kart Var Mı? *</label><select v-model="form.maviKart"><option value="">Seçiniz</option><option>Evet</option><option>Hayır</option></select></div>
              <div class="input-field"><label>Acenta Aracılığıyla Geldim *</label><select v-model="form.acentaGelis"><option value="">Seçiniz</option><option>Evet</option><option>Hayır</option></select></div>
              <div class="input-field"><label>Acenta Adı *</label><input type="text" v-model="form.acentaAdi" /></div>
            </div>
          </div>
          <div class="photo-side">
            <div class="photo-box">
              <img v-if="fotografOnizlemeUrl" :src="fotografOnizlemeUrl" alt="Önizleme" class="preview-img" />
              <span v-else>📷 Fotoğraf</span>
            </div>
            <input type="file" ref="photoInput" style="display: none" accept="image/*" @change="onPhotoSelected" />
            <button class="upload-photo-btn" @click="$refs.photoInput.click()">📁 Fotoğraf Seç</button>
          </div>
        </div>
      </div>

      <!-- 2. LİSE EĞİTİM BİLGİLERİ -->
      <div v-else-if="currentStep === 2" class="form-step">
        <div class="form-grid">
          <div class="input-field full"><label>Mezun Olduğu/Olacağı Lise Adı</label><input type="text" v-model="form.liseAdi" /></div>
          <div class="input-field full"><label>Mezun Olduğu Alan, Kol Veya Bölüm Adı</label><input type="text" v-model="form.liseBolum" /></div>
          <div class="input-field">
            <label>Ülke</label>
            <select v-model="form.liseUlkeIso" @change="onLiseUlkeChange">
              <option value="">Ülke Seçiniz</option>
              <option v-for="c in countries" :key="c.isoCode" :value="c.isoCode">{{ c.name }}</option>
            </select>
          </div>
          <div class="input-field">
            <label>İl / Şehir</label>
            <select v-model="form.liseIl" :disabled="!form.liseUlkeIso">
              <option value="">Önce Ülke Seçiniz</option>
              <option v-for="s in liseStates" :key="s.isoCode" :value="s.name">{{ s.name }}</option>
            </select>
          </div>
          <div class="input-field">
            <label>Lise Not Sistemi</label>
            <select v-model="form.liseNotSistemi">
              <option value="">Seçiniz</option>
              <option>100'lük Sistem</option>
              <option>4'lük Sistem</option>
            </select>
          </div>
          <div class="input-field"><label>Lise Not Ortalaması</label><input type="number" step="0.01" v-model="form.liseOrtalama" /></div>
          <div class="input-field"><label>Lise Mezuniyet Tarihi</label><input type="date" v-model="form.liseTarih" :max="bugun" /></div>
        </div>
      </div>

      <!-- 3. İLETİŞİM BİLGİLERİ -->
      <div v-else-if="currentStep === 3" class="form-step">
        <div class="form-grid">
          <div class="input-field">
            <label>Ülke</label>
            <select v-model="form.iletisimUlkeIso" @change="onIletisimUlkeChange">
              <option value="">Ülke Seçiniz</option>
              <option v-for="c in countries" :key="c.isoCode" :value="c.isoCode">{{ c.name }}</option>
            </select>
          </div>
          <div class="input-field">
            <label>İl / Eyalet</label>
            <select v-model="form.iletisimIlIso" :disabled="!form.iletisimUlkeIso" @change="onIletisimIlChange">
              <option value="">Önce Ülke Seçiniz</option>
              <option v-for="s in iletisimStates" :key="s.isoCode" :value="s.isoCode">{{ s.name }}</option>
            </select>
          </div>
          <div class="input-field">
            <label>İlçe</label>
            <select v-model="form.iletisimIlce" :disabled="!form.iletisimIlIso">
              <option value="">Önce İl Seçiniz</option>
              <option v-for="city in iletisimCities" :key="city.name" :value="city.name">{{ city.name }}</option>
            </select>
          </div>
          <div class="input-field full"><label>Adres</label><textarea v-model="form.adres" rows="4"></textarea></div>
          <div class="input-field"><label>E-Posta</label><input type="email" v-model="form.eposta" /></div>
          <div class="input-field"><label>Sabit Telefon</label><input type="text" v-model="form.sabitTel" /></div>
          <div class="input-field"><label>GSM Numarası</label><input type="text" v-model="form.gsm" /></div>
        </div>
      </div>

      <!-- 4. BELGELER -->
      <div v-else-if="currentStep === 4" class="form-step">
        <table class="custom-table">
          <thead>
            <tr>
              <th>#</th>
              <th>Dosya Adı</th>
              <th>Puan (varsa)</th>
              <th style="text-align: right;">Belgeyi Yükle ve Kaydet</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(doc, index) in documents" :key="index">
              <td>{{ index + 1 }}</td>
              <td>{{ doc.name }}</td>
              <td>
                <input
                  type="text"
                  v-model="secilenPuanlar[doc.name]"
                  placeholder="Örn: 85"
                  style="width: 80px; padding: 6px 8px; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 12.5px;"
                />
              </td>
              <td style="text-align: right; display: flex; gap: 8px; justify-content: flex-end;">
                <input type="file" :ref="el => fileInputs[index] = el" style="display: none" @change="e => handleFileChange(e, doc.name)" accept=".jpg,.jpeg,.png,.pdf" />
                <button class="btn-green" @click="triggerFileInput(index)">+ Dosya Seç</button>
                <button class="btn-cyan" @click="saveDocument(doc.name)">💾 Kaydet</button>
              </td>
            </tr>
          </tbody>
        </table>
        <p class="hint-text">İzin verilen dosya türleri: JPG, PNG, PDF. Maksimum dosya boyutu 10 MB.</p>
        <div class="sub-table-box">
          <h4>Kaydedilen Belgeler</h4>
          <table>
            <thead><tr><th>Dosya Adı</th><th>Yüklenen Dosya</th><th>Puan</th></tr></thead>
            <tbody>
              <tr v-if="yuklenenBelgelerListesi.length === 0">
                <td colspan="3" style="color: #94a3b8; text-align: center;">Kayıt Bulunamadı</td>
              </tr>
              <tr v-for="(item, i) in yuklenenBelgelerListesi" :key="i">
                <td>{{ item.tur }}</td>
                <td style="color: #16a34a; font-weight: 600;">{{ item.dosyaAdi }} (Yüklendi)</td>
                <td>{{ item.puan || '-' }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- 5. SINAV BİLGİLERİ -->
      <div v-else-if="currentStep === 5" class="form-step">
        <div class="warning-banner">
          Sadece bir sınav belgesi yükleyiniz. / Only upload one Exam Document. Önce Sınav Belgesi, sonra Sınav Belgesinin Türkçe Tercümesini yükleyiniz. Ardından Kaydet yapınız.
        </div>
        <div class="form-grid">
          <div class="input-field">
            <label>Sınav Türü *</label>
            <select v-model="form.sinavTuru" @change="onSinavTuruChange">
              <option>TR-YÖS</option>
              <option>SAT</option>
              <option>YÖS</option>
            </select>
          </div>
          <div class="input-field">
            <label>Sınav Adı</label>
            <input type="text" v-model="form.sinavAdi" disabled style="background: #f1f5f9; color: #475569;" />
          </div>
          <div class="input-field"><label>Sınav Tarihi</label><input type="date" v-model="form.sinavTarihi" :max="bugun" /></div>
          <div class="input-field">
            <label>Sınav Not Sistemi</label>
            <select v-model="form.sinavNotSistemi">
              <option value="">Seçiniz</option>
              <option>100'lük Sistem</option>
              <option>Puan Sistemi</option>
            </select>
          </div>
          <div class="input-field"><label>Puan</label><input type="text" v-model="form.sinavPuani" placeholder="Puan giriniz" /></div>
        </div>
      </div>

      <!-- 6. TERCİH BİLGİLERİ -->
      <div v-else-if="currentStep === 6" class="form-step">
        <div class="info-note">
          - En az 1 (bir), en fazla 4 (dört) tercih yapma zorunluluğu vardır. Sıralama önemlidir: ilk eklediğiniz tercih 1. tercihinizdir.
        </div>

        <div
          v-for="(tercih, index) in form.tercihler"
          :key="index"
          class="tercih-row"
        >
          <div class="tercih-row-header">
            <span class="tercih-badge">{{ index + 1 }}. Tercih</span>
            <button
              v-if="form.tercihler.length > 1"
              class="tercih-remove-btn"
              @click="tercihSil(index)"
              type="button"
            >✕ Kaldır</button>
          </div>
          <div class="form-grid">
            <div class="input-field full">
              <label>Fakülte – Yüksekokul-Meslek Yüksekokulu</label>
              <select v-model="tercih.fakulte" @change="onTercihFakulteChange(index)">
                <option value="">Fakülte Seçiniz</option>
                <option v-for="fak in Object.keys(rteuFakulteler)" :key="fak" :value="fak">{{ fak }}</option>
              </select>
            </div>
            <div class="input-field full">
              <label>Bölüm - Program Adı</label>
              <select v-model="tercih.bolum" :disabled="!tercih.fakulte">
                <option value="">Önce Fakülte Seçiniz</option>
                <option v-for="bolum in bolumleriGetir(tercih.fakulte)" :key="bolum" :value="bolum">{{ bolum }}</option>
              </select>
            </div>
          </div>
        </div>

        <button
          v-if="form.tercihler.length < 4"
          class="tercih-add-btn"
          @click="tercihEkle"
          type="button"
        >+ Yeni Tercih Ekle ({{ form.tercihler.length }}/4)</button>
      </div>

      <!-- 7. ASKERLİK BİLGİLERİ VE ONAY -->
      <div v-else-if="currentStep === 7" class="form-step">
        <div v-if="askerlikBilgisiGerekli" class="form-grid">
          <div class="input-field full">
            <label>Askerlik Durumu *</label>
            <select v-model="form.askerlikDurumu">
              <option value="">Seçiniz</option>
              <option>Yapıldı</option>
              <option>Muaf</option>
              <option>Tecilli</option>
              <option>Yapılmadı</option>
            </select>
          </div>
          <div class="input-field" v-if="form.askerlikDurumu === 'Tecilli'">
            <label>Tecil Tarihi *</label>
            <input type="date" v-model="form.tecilTarihi" />
          </div>
          <div class="input-field" v-if="form.askerlikDurumu === 'Tecilli'">
            <label>Askerlik Dairesi *</label>
            <input type="text" v-model="form.askerlikDairesi" />
          </div>
        </div>
        <div v-else class="info-note">
          Askerlik bilgileri yalnızca T.C. vatandaşı erkek adaylardan istenmektedir.
        </div>

        <div class="kvkk-box">
          <h4>KVKK Aydınlatma Metni</h4>
          <div class="kvkk-text">
            Bu başvuru formunda paylaştığınız kimlik, iletişim ve eğitim bilgileri,
            6698 sayılı Kişisel Verilerin Korunması Kanunu (KVKK) kapsamında yalnızca
            başvurunuzun değerlendirilmesi, kayıt işlemlerinin yürütülmesi ve ilgili
            mevzuattan doğan yükümlülüklerin yerine getirilmesi amacıyla işlenir ve
            saklanır. Verileriniz, yasal olarak yetkili kurum ve kuruluşlar dışında
            üçüncü kişilerle paylaşılmaz. KVKK kapsamındaki haklarınız (bilgi talep
            etme, düzeltme, silme vb.) hakkında ilgili birimle iletişime geçebilirsiniz.
          </div>
          <label class="kvkk-check">
            <input type="checkbox" v-model="form.kvkkOnay" />
            KVKK Aydınlatma Metni'ni okudum, anladım ve kişisel verilerimin yukarıda
            belirtilen amaçlarla işlenmesini onaylıyorum. *
          </label>
        </div>
      </div>

      <!-- Alt Butonlar -->
      <div class="wizard-footer">
        <button class="nav-btn" @click="currentStep--" :disabled="currentStep === 1">Önceki</button>
        <button v-if="currentStep < 7" class="nav-btn primary" @click="currentStep++">Sonraki</button>
        <button v-else class="submit-app-btn" :disabled="isSubmitting" @click="submitApplication">
          {{ isSubmitting ? 'Gönderiliyor...' : '✔ Başvurumu Gönder' }}
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, defineEmits, defineProps } from 'vue'
import { Country, State, City } from 'country-state-city'

const props = defineProps({
  token: { type: String, default: '' } // JWT token; App.vue'dan geliyor
})

const emit = defineEmits(['basvuru-tamamlandi'])

const API_BASE = 'https://localhost:7202/api'

const currentStep = ref(1)
const tabs = ['Kişisel Bilgiler', 'Lise Eğitim Bilgileri', 'İletişim Bilgileri', 'Belgeler', 'Sınav Bilgileri', 'Tercih Bilgileri', 'Onay']

const bugun = new Date().toISOString().split('T')[0]

const countries = ref([])
const liseStates = ref([])
const iletisimStates = ref([])
const iletisimCities = ref([])

const rteuFakulteler = {
  'Mühendislik ve Mimarlık Fakültesi': ['Yazılım Mühendisliği', 'Bilgisayar Mühendisliği', 'Elektrik-Elektronik Mühendisliği', 'Makine Mühendisliği', 'İnşaat Mühendisliği', 'Mimarlık'],
  'Tıp Fakültesi': ['Tıp'],
  'İktisadi ve İdari Bilimler Fakültesi': ['İşletme', 'İktisat', 'Siyaset Bilimi ve Kamu Yönetimi', 'Uluslararası İlişkiler', 'Uluslararası Ticaret ve Lojistik'],
  'Fen-Edebiyat Fakültesi': ['Matematik', 'Fizik', 'Kimya', 'Biyoloji', 'Türk Dili ve Edebiyatı', 'Tarih', 'Sosyoloji', 'İngiliz Dili ve Edebiyatı'],
  'Su Ürünleri Fakültesi': ['Su Ürünleri Mühendisliği'],
  'İlahiyat Fakültesi': ['İlahiyat', 'İlköğretim Din Kültürü ve Ahlak Bilgisi Eğitimi'],
  'Eğitim Fakültesi': ['Sınıf Eğitimi', 'Okul Öncesi Eğitimi', 'Rehberlik ve Psikolojik Danışmanlık', 'Fen Bilgisi Eğitimi']
}

const bolumleriGetir = (fakulte) => {
  return fakulte ? (rteuFakulteler[fakulte] || []) : []
}

const onTercihFakulteChange = (index) => {
  form.value.tercihler[index].bolum = ''
}

const tercihEkle = () => {
  if (form.value.tercihler.length >= 4) return
  form.value.tercihler.push({ fakulte: '', bolum: '' })
}

const tercihSil = (index) => {
  if (form.value.tercihler.length <= 1) return
  form.value.tercihler.splice(index, 1)
}

const onSinavTuruChange = () => {
  if (form.value.sinavTuru === 'TR-YÖS') {
    form.value.sinavAdi = 'Türkiye Yurt Dışından Öğrenci Kabul Sınavı (TR-YÖS)'
  } else if (form.value.sinavTuru === 'SAT') {
    form.value.sinavAdi = 'Scholastic Assessment Test (SAT)'
  } else if (form.value.sinavTuru === 'YÖS') {
    form.value.sinavAdi = 'Yurt Dışından Öğrenci Kabul Sınavı (YÖS)'
  }
}

const toast = ref({ show: false, message: '', type: 'success' })
const showToast = (msg, type = 'success') => {
  toast.value = { show: true, message: msg, type }
  setTimeout(() => { toast.value.show = false }, 3000)
}

onMounted(() => {
  countries.value = Country.getAllCountries()
})

const onLiseUlkeChange = () => {
  form.value.liseIl = ''
  if (!form.value.liseUlkeIso) {
    liseStates.value = []
    return
  }
  liseStates.value = State.getStatesOfCountry(form.value.liseUlkeIso)
}

const onIletisimUlkeChange = () => {
  form.value.iletisimIlIso = ''
  form.value.iletisimIl = ''
  form.value.iletisimIlce = ''
  iletisimStates.value = []
  iletisimCities.value = []

  if (!form.value.iletisimUlkeIso) return
  iletisimStates.value = State.getStatesOfCountry(form.value.iletisimUlkeIso)
}

const onIletisimIlChange = () => {
  form.value.iletisimIlce = ''
  iletisimCities.value = []

  if (!form.value.iletisimUlkeIso || !form.value.iletisimIlIso) return

  const selectedState = iletisimStates.value.find(s => s.isoCode === form.value.iletisimIlIso)
  if (selectedState) {
    form.value.iletisimIl = selectedState.name
  }

  iletisimCities.value = City.getCitiesOfState(form.value.iletisimUlkeIso, form.value.iletisimIlIso)
}

const form = ref({
  tc: '', pasaport: '', ad: '', soyad: '', eposta: '',
  uyruk: '', ikinciUyruk: '', cinsiyet: 'Kadın', anaAdi: '', babaAdi: '', dogumYeri: '', dogumTarihi: '',
  maviKart: '', acentaGelis: '', acentaAdi: '',
  liseAdi: '', liseBolum: '', liseUlkeIso: '', liseIl: '', liseNotSistemi: '', liseOrtalama: 0, liseTarih: '',
  iletisimUlkeIso: '', iletisimIlIso: '', iletisimIl: '', iletisimIlce: '', adres: '', sabitTel: '', gsm: '',
  sinavTuru: 'TR-YÖS', sinavAdi: 'Türkiye Yurt Dışından Öğrenci Kabul Sınavı (TR-YÖS)', sinavTarihi: '', sinavNotSistemi: '', sinavPuani: '',
  tercihler: [{ fakulte: '', bolum: '' }],
  askerlikDurumu: '', tecilTarihi: '', askerlikDairesi: '',
  kvkkOnay: false
})

// Askerlik bilgileri yalnızca T.C. vatandaşı erkek adaylardan istenir.
const askerlikBilgisiGerekli = computed(() =>
  form.value.uyruk === 'Turkey' && form.value.cinsiyet === 'Erkek'
)

const photoInput = ref(null)
const secilenFotografDosyasi = ref(null)
const fotografOnizlemeUrl = ref('')

const onPhotoSelected = (event) => {
  const file = event.target.files[0]
  if (file) {
    secilenFotografDosyasi.value = file
    fotografOnizlemeUrl.value = URL.createObjectURL(file)
    showToast('Fotoğraf başarıyla eklendi!')
  }
}

const documents = [
  { name: 'Lise Diploması (Aslı)' },
  { name: 'Lise Transkript (Aslı)' },
  { name: 'Lise Diploması (Türkçe Tercümesi)' },
  { name: 'Lise Transkript (Türkçe Tercümesi)' },
  { name: 'Pasaport / Passport' },
  { name: 'Mavi Kart Belgesi' }
]

const fileInputs = ref([])
const secilenDosyalar = ref({})
const secilenPuanlar = ref({})
const yuklenenBelgelerListesi = ref([])

const triggerFileInput = (index) => {
  if (fileInputs.value[index]) {
    fileInputs.value[index].click()
  }
}

const handleFileChange = (event, docName) => {
  const file = event.target.files[0]
  if (file) {
    secilenDosyalar.value[docName] = file
  }
}

const saveDocument = (docName) => {
  const dosya = secilenDosyalar.value[docName]
  if (!dosya) {
    showToast('Lütfen önce bir dosya seçin!', 'error')
    return
  }
  const puan = secilenPuanlar.value[docName] || ''
  const mevcut = yuklenenBelgelerListesi.value.find(x => x.tur === docName)
  if (mevcut) {
    mevcut.dosyaAdi = dosya.name
    mevcut.puan = puan
  } else {
    yuklenenBelgelerListesi.value.push({ tur: docName, dosyaAdi: dosya.name, puan })
  }
  showToast(docName + ' başarıyla kaydedildi!')
}

const isSubmitting = ref(false)

const submitApplication = async () => {
  if (isSubmitting.value) return

  if (!props.token) {
    showToast('Oturumunuz sona ermiş, lütfen tekrar giriş yapın!', 'error')
    return
  }

  if (!form.value.tc && !form.value.pasaport) {
    showToast('TC Kimlik No veya Pasaport No zorunludur!', 'error')
    currentStep.value = 1
    return
  }
  if (!form.value.eposta) {
    showToast('E-Posta adresi zorunludur!', 'error')
    currentStep.value = 1
    return
  }

  const doluTercihler = form.value.tercihler.filter(t => t.bolum)
  if (doluTercihler.length === 0) {
    showToast('Lütfen en az bir program tercihi seçiniz!', 'error')
    currentStep.value = 6
    return
  }

  if (askerlikBilgisiGerekli.value) {
    if (!form.value.askerlikDurumu) {
      showToast('Lütfen askerlik durumunuzu seçiniz!', 'error')
      currentStep.value = 7
      return
    }
    if (form.value.askerlikDurumu === 'Tecilli' && (!form.value.tecilTarihi || !form.value.askerlikDairesi)) {
      showToast('Tecil tarihi ve askerlik dairesi zorunludur!', 'error')
      currentStep.value = 7
      return
    }
  }

  if (!form.value.kvkkOnay) {
    showToast('Devam etmek için KVKK Aydınlatma Metni\'ni onaylamanız gerekmektedir!', 'error')
    currentStep.value = 7
    return
  }

  isSubmitting.value = true
  try {
    const formData = new FormData()

    // NOT: adayOgrenciID artık gönderilmiyor. Backend kimliği token'dan okuyor,
    // formdan gönderilse bile dikkate almıyor.
    formData.append('tcKimlikNu', form.value.tc || '')
    formData.append('pasaportNo', form.value.pasaport || '')
    formData.append('ad', form.value.ad || '')
    formData.append('soyad', form.value.soyad || '')
    formData.append('ePosta', form.value.eposta || '')
    formData.append('uyrukAdi', form.value.uyruk || '')
    formData.append('ikinciUyrukAdi', form.value.ikinciUyruk || '')
    formData.append('cinsiyetAdi', form.value.cinsiyet || '')
    formData.append('anaAdi', form.value.anaAdi || '')
    formData.append('babaAdi', form.value.babaAdi || '')
    formData.append('dogumYeri', form.value.dogumYeri || '')
    if (form.value.dogumTarihi) formData.append('dogumTarihi', form.value.dogumTarihi)
    formData.append('hasMaviKart', form.value.maviKart === 'Evet' ? 'true' : 'false')
    formData.append('hasAcenta', form.value.acentaGelis === 'Evet' ? 'true' : 'false')
    formData.append('acentaAdi', form.value.acentaAdi || '')

    formData.append('liseAdi', form.value.liseAdi || '')
    formData.append('liseAlan', form.value.liseBolum || '')
    const liseUlkeAdi = countries.value.find(c => c.isoCode === form.value.liseUlkeIso)?.name || ''
    formData.append('liseUlke', liseUlkeAdi)
    formData.append('liseSehir', form.value.liseIl || '')
    if (form.value.liseNotSistemi) {
      formData.append('liseNotSistemi', form.value.liseNotSistemi === "100'lük Sistem" ? '100' : '4')
    }
    if (form.value.liseOrtalama) formData.append('liseNot', String(parseFloat(form.value.liseOrtalama)))
    formData.append('liseMezuniyetTarih', form.value.liseTarih || '')

    const iletisimUlkeAdi = countries.value.find(c => c.isoCode === form.value.iletisimUlkeIso)?.name || ''
    formData.append('iletisimUlke', iletisimUlkeAdi)
    formData.append('iletisimIl', form.value.iletisimIl || '')
    formData.append('iletisimIlce', form.value.iletisimIlce || '')
    formData.append('iletisimAdres', form.value.adres || '')
    formData.append('iletisimEPosta', form.value.eposta || '')
    formData.append('iletisimSabitTel', form.value.sabitTel || '')
    formData.append('iletisimCepTel', form.value.gsm || '')

    doluTercihler.forEach(t => {
      formData.append('tercihFakulteler', t.fakulte || '')
      formData.append('tercihBolumler', t.bolum)
    })

    formData.append('sinavTuru', form.value.sinavTuru || '')
    formData.append('sinavAdi', form.value.sinavAdi || '')
    if (form.value.sinavTarihi) formData.append('sinavTarihi', form.value.sinavTarihi)
    formData.append('sinavNotSistemi', form.value.sinavNotSistemi || '')
    formData.append('sinavPuani', form.value.sinavPuani || '')

    if (askerlikBilgisiGerekli.value) {
      formData.append('askerlikDurumu', form.value.askerlikDurumu || '')
      if (form.value.askerlikDurumu === 'Tecilli') {
        if (form.value.tecilTarihi) formData.append('tecilTarihi', form.value.tecilTarihi)
        formData.append('askerlikDairesi', form.value.askerlikDairesi || '')
      }
    }
    formData.append('kvkkOnay', form.value.kvkkOnay ? 'true' : 'false')

    if (secilenFotografDosyasi.value) {
      formData.append('fotograf', secilenFotografDosyasi.value)
    }

    Object.keys(secilenDosyalar.value).forEach((docName) => {
      formData.append('belgeler', secilenDosyalar.value[docName])
      formData.append('belgeTurleri', docName)
      formData.append('belgePuanlari', secilenPuanlar.value[docName] || '')
    })

    const response = await fetch(`${API_BASE}/basvuru/olustur`, {
      method: 'POST',
      headers: {
        // DÜZELTME: Artık her istekte JWT token gönderiliyor.
        'Authorization': `Bearer ${props.token}`
      },
      body: formData
    })

    const data = await response.json()

    if (response.status === 401) {
      showToast('Oturumunuz sona ermiş, lütfen tekrar giriş yapın!', 'error')
      return
    }

    if (response.ok) {
      showToast('Başvurunuz başarıyla kaydedildi!')
      setTimeout(() => {
        emit('basvuru-tamamlandi')
      }, 1200)
    } else {
      showToast(data.message || 'Başvuru kaydedilemedi!', 'error')
    }
  } catch (error) {
    showToast('Sunucuya bağlanılamadı!', 'error')
  } finally {
    isSubmitting.value = false
  }
}
</script>

<style scoped>
.wizard-wrapper { max-width: 100%; position: relative; }
.toast-notification { position: fixed; top: 20px; right: 20px; padding: 12px 20px; border-radius: 8px; font-weight: 600; font-size: 13px; z-index: 9999; box-shadow: 0 10px 15px -3px rgba(0,0,0,0.1); animation: fadeIn 0.3s ease; }
.toast-notification.success { background: #f0fdf4; color: #15803d; border: 1px solid #dcfce7; }
.toast-notification.error { background: #fef2f2; color: #b91c1c; border: 1px solid #fee2e2; }

@keyframes fadeIn { from { opacity: 0; transform: translateY(-10px); } to { opacity: 1; transform: translateY(0); } }

.wizard-tabs { display: flex; gap: 4px; margin-bottom: 20px; background: #e2e8f0; padding: 4px; border-radius: 8px; }
.wizard-tabs button { flex: 1; padding: 10px; border: none; background: transparent; font-weight: 600; font-size: 12.5px; color: #475569; cursor: pointer; border-radius: 6px; }
.wizard-tabs button.active { background: #0f172a; color: white; }
.wizard-card { background: #fff; padding: 30px; border-radius: 12px; border: 1px solid #e2e8f0; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.02); }

.form-grid-with-photo { display: flex; gap: 20px; }
.inputs-side { flex: 1; display: flex; flex-direction: column; gap: 14px; }
.form-row { display: grid; grid-template-columns: repeat(4, 1fr); gap: 12px; }
.form-grid { display: grid; grid-template-columns: repeat(2, 1fr); gap: 16px; }
.input-field { display: flex; flex-direction: column; gap: 6px; }
.input-field.full { grid-column: span 2; }
.input-field label { font-size: 11.5px; font-weight: 600; color: #475569; }
.input-field input, .input-field select, .input-field textarea { padding: 9px 12px; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 13px; background: #fff; outline: none; }
.input-field input:focus, .input-field select:focus, .input-field textarea:focus { border-color: #0f172a; }

.photo-side { width: 130px; display: flex; flex-direction: column; align-items: center; gap: 10px; }
.photo-box { width: 120px; height: 150px; border: 1px solid #cbd5e1; border-radius: 6px; background: #f8fafc; display: flex; align-items: center; justify-content: center; font-size: 12px; color: #64748b; overflow: hidden; }
.preview-img { width: 100%; height: 100%; object-fit: cover; }
.upload-photo-btn { background: #fff; border: 1px solid #cbd5e1; padding: 6px 10px; border-radius: 6px; cursor: pointer; font-size: 11px; font-weight: 600; }

.custom-table { width: 100%; border-collapse: collapse; margin-bottom: 8px; }
.custom-table th, .custom-table td { padding: 10px 14px; border-bottom: 1px solid #e2e8f0; font-size: 13px; text-align: left; }
.custom-table th { background: #f8fafc; font-weight: 700; color: #475569; }
.btn-green { background: #16a34a; color: white; border: none; padding: 6px 12px; border-radius: 6px; font-weight: 600; font-size: 12px; cursor: pointer; }
.btn-cyan { background: #0891b2; color: white; border: none; padding: 6px 12px; border-radius: 6px; font-weight: 600; font-size: 12px; cursor: pointer; }

.hint-text { font-size: 11.5px; color: #94a3b8; margin-bottom: 20px; }

.sub-table-box { margin-top: 10px; border: 1px solid #e2e8f0; border-radius: 8px; overflow: hidden; }
.sub-table-box h4 { padding: 10px 14px; background: #f8fafc; font-size: 13px; border-bottom: 1px solid #e2e8f0; color: #334155; }
.sub-table-box table { width: 100%; border-collapse: collapse; }
.sub-table-box th, .sub-table-box td { padding: 10px 14px; font-size: 12.5px; border-bottom: 1px solid #f1f5f9; text-align: left; }

.warning-banner { background: #fef2f2; border: 1px solid #fecaca; color: #b91c1c; padding: 12px; border-radius: 6px; font-size: 12.5px; margin-bottom: 20px; line-height: 1.4; }
.kvkk-box { margin-top: 20px; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px; background: #f8fafc; }
.kvkk-box h4 { font-size: 13px; color: #334155; margin-bottom: 8px; }
.kvkk-text { font-size: 12px; color: #475569; line-height: 1.5; max-height: 160px; overflow-y: auto; padding: 10px; background: #fff; border: 1px solid #e2e8f0; border-radius: 6px; margin-bottom: 12px; }
.kvkk-check { display: flex; align-items: flex-start; gap: 8px; font-size: 12.5px; color: #334155; font-weight: 600; cursor: pointer; }
.kvkk-check input { margin-top: 3px; }
.info-note { background: #fefce8; border: 1px solid #fef08a; color: #854d0e; padding: 12px; border-radius: 6px; font-size: 12px; margin-bottom: 15px; }

.tercih-row { border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px; margin-bottom: 14px; background: #f8fafc; }
.tercih-row-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 12px; }
.tercih-badge { background: #0f172a; color: #fff; font-size: 11.5px; font-weight: 700; padding: 4px 10px; border-radius: 6px; }
.tercih-remove-btn { background: #fef2f2; color: #b91c1c; border: 1px solid #fecaca; padding: 4px 10px; border-radius: 6px; font-size: 11.5px; font-weight: 600; cursor: pointer; }
.tercih-add-btn { background: #eff6ff; color: #1d4ed8; border: 1px dashed #93c5fd; padding: 10px 16px; border-radius: 8px; font-size: 13px; font-weight: 600; cursor: pointer; width: 100%; }

.wizard-footer { display: flex; justify-content: space-between; margin-top: 30px; border-top: 1px solid #f1f5f9; padding-top: 20px; }
.nav-btn { padding: 10px 20px; background: #e2e8f0; border: none; border-radius: 8px; font-weight: 600; cursor: pointer; color: #334155; }
.nav-btn.primary { background: #0f172a; color: white; }
.submit-app-btn { padding: 10px 24px; background: #16a34a; color: white; border: none; border-radius: 8px; font-weight: 600; cursor: pointer; }
.submit-app-btn:disabled { background: #94a3b8; cursor: not-allowed; }
</style>