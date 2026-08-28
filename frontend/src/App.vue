<template>
  <!-- 1. KURUMSAL GİRİŞ / KAYIT EKRANI -->
  <div v-if="currentView === 'auth'" class="auth-wrapper">
    <div class="auth-card">
      <div class="lang-toggle-top">
        <button @click="toggleLang" class="lang-btn">{{ lang === 'TR' ? 'English (EN)' : 'Türkçe (TR)' }}</button>
      </div>
      <div class="header-box">
        <div class="portal-brand">{{ lang === 'TR' ? 'RTEÜ ULUSLARARASI ÖĞRENCİ PORTALI' : 'RTEU INTERNATIONAL STUDENT PORTAL' }}</div>
        <h1>{{ lang === 'TR' ? 'Uluslararası Aday Başvurusu' : 'International Student Application' }}</h1>
        <p>{{ lang === 'TR' ? 'T.C. Recep Tayyip Erdoğan Üniversitesi Aday Kabul Sistemi' : 'Recep Tayyip Erdoğan University Candidate Admission System' }}</p>
      </div>

      <div class="nav-tabs">
        <button :class="{ active: authTab === 'login' }" @click="authTab = 'login'">{{ lang === 'TR' ? 'Oturum Aç' : 'Sign In' }}</button>
        <button :class="{ active: authTab === 'register' }" @click="authTab = 'register'">{{ lang === 'TR' ? 'Aday Kaydı Ol' : 'Register' }}</button>
      </div>

      <form v-if="authTab === 'login'" @submit.prevent="handleLogin" class="form-content">
        <div class="input-field">
          <label>{{ lang === 'TR' ? 'E-posta Adresi' : 'Email Address' }}</label>
          <input type="text" v-model="loginForm.ePosta" placeholder="ornek@domain.com" required />
        </div>
        <div class="input-field">
          <label>{{ lang === 'TR' ? 'Şifre' : 'Password' }}</label>
          <input type="password" v-model="loginForm.sifre" placeholder="••••••••" required />
        </div>
        <button type="submit" class="primary-btn">{{ lang === 'TR' ? 'Sisteme Giriş Yap' : 'Sign In' }}</button>

        <div class="sub-links">
          <button type="button" class="text-link" @click="authTab = 'forgot'">{{ lang === 'TR' ? 'Şifremi Unuttum' : 'Forgot Password' }}</button>
          <button type="button" class="text-link" @click="authTab = 'verify'">{{ lang === 'TR' ? 'Kayıt Onur Kodu' : 'Verification Code' }}</button>
        </div>
      </form>

      <form v-else-if="authTab === 'register'" @submit.prevent="handleRegister" class="form-content">
        <div class="row-inputs">
          <div class="input-field">
            <label>{{ lang === 'TR' ? 'Ad' : 'First Name' }}</label>
            <input type="text" v-model="registerForm.ad" placeholder="Adınız" required />
          </div>
          <div class="input-field">
            <label>{{ lang === 'TR' ? 'Soyad' : 'Last Name' }}</label>
            <input type="text" v-model="registerForm.soyad" placeholder="Soyadınız" required />
          </div>
        </div>
        <div class="input-field">
          <label>{{ lang === 'TR' ? 'E-posta Adresi' : 'Email Address' }}</label>
          <input type="email" v-model="registerForm.ePosta" placeholder="ornek@domain.com" required />
        </div>
        <div class="input-field">
          <label>{{ lang === 'TR' ? 'Şifre Belirle' : 'Password' }}</label>
          <input type="password" v-model="registerForm.sifre" placeholder="••••••••" required />
        </div>
        <button type="submit" class="primary-btn accent">{{ lang === 'TR' ? 'Hesap Oluştur' : 'Create Account' }}</button>
        <button type="button" class="back-link" @click="authTab = 'login'">{{ lang === 'TR' ? 'Zaten hesabınız var mı? Oturum açın' : 'Already have an account? Sign in' }}</button>
      </form>

      <div v-if="message" :class="['alert-box', isSuccess ? 'success' : 'error']">
        {{ message }}
      </div>
    </div>
  </div>

  <!-- 2. KURUMSAL ÖĞRENCİ PANELİ (DASHBOARD) -->
  <div v-else class="dashboard-layout">
    <aside class="sidebar">
      <div class="sidebar-brand">
        <h2>RTEÜ</h2>
        <span>{{ lang === 'TR' ? 'Uluslararası Aday Yönetimi' : 'International Admissions' }}</span>
      </div>
      <nav class="sidebar-nav">
        <a href="#" class="nav-item" @click.prevent="dashboardView = 'list'; fetchBasvurular();">
          <span class="icon">🏠</span> {{ lang === 'TR' ? 'Anasayfa' : 'Home' }}
        </a>
        <div class="nav-group active-group">
          <span class="nav-item parent"><span class="icon">🎓</span> {{ lang === 'TR' ? 'Aday İşlemleri' : 'Candidate Actions' }}</span>
          <a href="#" class="nav-sub-item active" @click.prevent="dashboardView = 'list'; fetchBasvurular();">{{ lang === 'TR' ? 'Aday Başvurularım' : 'My Applications' }}</a>
        </div>
      </nav>
      <div class="sidebar-footer">
        <small>Sürüm v2.7 - JWT Kimlik Doğrulamalı</small>
      </div>
    </aside>

    <div class="main-content-area">
      <header class="topbar">
        <div class="topbar-left">
          <span class="welcome-text">{{ lang === 'TR' ? 'Hoş geldiniz,' : 'Welcome,' }} <strong>{{ userName }}</strong></span>
        </div>
        <div class="topbar-right">
          <button @click="toggleLang" class="lang-selector-btn">{{ lang === 'TR' ? '🌐 English' : '🌐 Türkçe' }}</button>
          <button class="logout-btn" @click="handleLogout">{{ lang === 'TR' ? 'Oturumu Kapat' : 'Sign Out' }}</button>
        </div>
      </header>

      <main class="content-body">
        <div class="page-header-row">
          <div>
            <h2 class="page-title">{{ lang === 'TR' ? 'Başvuru İşlemleri' : 'Application Operations' }}</h2>
            <p class="page-subtitle">{{ lang === 'TR' ? 'Üniversitemiz programlarına yaptığınız veya yapabileceğiniz başvuruları bu alandan yönetebilirsiniz.' : 'You can manage your applications from this area.' }}</p>
          </div>
          <button v-if="dashboardView === 'list'" class="new-app-btn" @click="dashboardView = 'wizard'">+ {{ lang === 'TR' ? 'Yeni Başvuru Oluştur' : 'Create New Application' }}</button>
          <button v-else class="new-app-btn secondary" @click="dashboardView = 'list'; fetchBasvurular();">← {{ lang === 'TR' ? 'Başvuru Listesine Dön' : 'Back to List' }}</button>
        </div>

        <!-- Liste Görünümü -->
        <template v-if="dashboardView === 'list'">
          <div class="guide-banner">
            <span class="banner-icon">ℹ️</span>
            <div>
            <strong>{{ lang === 'TR' ? 'Önemli Bilgilendirme:' : 'Important Notice:' }}</strong> {{ lang === 'TR' ? 'Uluslararası öğrenci başvuru kılavuzunu dikkatle inceleyiniz.' : 'Please carefully review the international student application guide.' }}
            <a href="https://iso.erdogan.edu.tr/" target="_blank">{{ lang === 'TR' ? 'Kılavuzu İncele' : 'View Guide' }}</a>
          </div>
          </div>

          <div class="table-card">
            <div class="table-header-flex">
              <h3>{{ lang === 'TR' ? 'Başvuru Listesi' : 'Application List' }}</h3>
              <span class="table-count">{{ lang === 'TR' ? 'Toplam Kayıt:' : 'Total Records:' }} {{ basvurularListesi.length }}</span>
            </div>
            <div class="table-responsive">
              <table>
                <thead>
                  <tr>
                    <th>#</th>
                    <th>{{ lang === 'TR' ? 'Başvuru Tarihi' : 'Application Date' }}</th>
                    <th>{{ lang === 'TR' ? 'Süreç Durumu' : 'Process Status' }}</th>
                    <th>{{ lang === 'TR' ? 'Değerlendirme' : 'Evaluation' }}</th>
                    <th>{{ lang === 'TR' ? 'Program / Açıklama' : 'Program / Description' }}</th>
                    <th>{{ lang === 'TR' ? 'Evrak Kontrolü' : 'Document Check' }}</th>
                    <th>{{ lang === 'TR' ? 'İşlemler' : 'Actions' }}</th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-if="basvurularListesi.length === 0">
                    <td colspan="7" class="empty-row">{{ lang === 'TR' ? 'Sistemde kayıtlı aktif başvurunuz bulunmamaktadır.' : 'No active applications found in the system.' }}</td>
                  </tr>
                  <tr v-for="(item, index) in basvurularListesi" :key="item.id || index">
                    <td class="fw-bold">0{{ index + 1 }}</td>
                    <td>{{ item.kayitTarihi ? new Date(item.kayitTarihi).toLocaleDateString() : '-' }}</td>
                    <td><span class="badge-status">{{ lang === 'TR' ? 'İnceleniyor' : 'Under Review' }}</span></td>
                    <td><span class="badge-pending">{{ lang === 'TR' ? 'Beklemede' : 'Pending' }}</span></td>
                    <td>{{ item.aciklama || 'Genel Başvuru' }}</td>
                    <td><span class="badge-success">{{ lang === 'TR' ? 'Tamamlandı' : 'Completed' }}</span></td>
                    <td><button class="action-link-btn" @click="detayIncele(item)">{{ lang === 'TR' ? 'Detayları Gör' : 'View Details' }}</button></td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </template>

        <!-- Sihirbaz Görünümü -->
        <template v-else>
          <BasvuruWizard :token="authToken" @basvuru-tamamlandi="handleBasvuruTamamlandi" />
        </template>
      </main>
    </div>
  </div>

  <!-- Detay Modalı -->
  <div v-if="selectedBasvuru" class="modal-overlay" @click.self="selectedBasvuru = null">
    <div class="modal-card detailed-modal">
      <div class="modal-header">
        <h3>{{ lang === 'TR' ? 'Başvuru Detay Belgesi' : 'Application Detail Document' }}</h3>
        <button class="close-modal-btn" @click="selectedBasvuru = null">✕</button>
      </div>
      <div class="modal-body">
        <div class="detail-section">
          <h4>{{ lang === 'TR' ? 'Kişisel Kimlik Bilgileri' : 'Personal Identity Information' }}</h4>
          <p><strong>{{ lang === 'TR' ? 'TC Kimlik / Pasaport No:' : 'TC ID / Passport No:' }}</strong> {{ selectedBasvuru.tcKimlikNu || selectedBasvuru.pasaportNo || '-' }}</p>
          <p><strong>{{ lang === 'TR' ? 'E-Posta Adresi:' : 'Email Address:' }}</strong> {{ selectedBasvuru.iletisimEPosta || '-' }}</p>
          <p><strong>{{ lang === 'TR' ? 'İletişim Telefonu:' : 'Contact Phone:' }}</strong> {{ selectedBasvuru.iletisimCepTel || '-' }}</p>
        </div>
        <div class="detail-section">
          <h4>{{ lang === 'TR' ? 'Mezuniyet ve Eğitim Bilgileri' : 'Graduation & Education Info' }}</h4>
          <p><strong>{{ lang === 'TR' ? 'Lise Kurumu:' : 'High School:' }}</strong> {{ selectedBasvuru.liseAdi || '-' }}</p>
          <p><strong>{{ lang === 'TR' ? 'Mezuniyet Alanı:' : 'Graduation Field:' }}</strong> {{ selectedBasvuru.liseAlan || '-' }}</p>
          <p><strong>{{ lang === 'TR' ? 'Lise Lokasyon:' : 'High School Location:' }}</strong> {{ selectedBasvuru.liseSehir || '-' }} / {{ selectedBasvuru.liseUlke || '-' }}</p>
          <p><strong>{{ lang === 'TR' ? 'Diploma Notu / Ortalaması:' : 'Diploma Grade / GPA:' }}</strong> {{ selectedBasvuru.liseNot || '-' }}</p>
        </div>
        <div class="detail-section">
          <h4>{{ lang === 'TR' ? 'Akademik Tercih Özeti' : 'Academic Preference Summary' }}</h4>
          <p><strong>{{ lang === 'TR' ? 'Seçilen Program:' : 'Selected Program:' }}</strong> {{ selectedBasvuru.aciklama || '-' }}</p>
          <p><strong>{{ lang === 'TR' ? 'Sistem Kayıt Zamanı:' : 'System Registration Time:' }}</strong> {{ selectedBasvuru.kayitTarihi ? new Date(selectedBasvuru.kayitTarihi).toLocaleString() : '-' }}</p>
        </div>
      </div>
      <div class="modal-footer">
        <button class="primary-btn sm" @click="selectedBasvuru = null">{{ lang === 'TR' ? 'Pencereyi Kapat' : 'Close Window' }}</button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import BasvuruWizard from './components/BasvuruWizard.vue'

const API_BASE = 'https://localhost:7202/api'
const TOKEN_STORAGE_KEY = 'rteu_auth_token'

const currentView = ref('auth')
const dashboardView = ref('list')
const authTab = ref('login')
const message = ref('')
const isSuccess = ref(false)
const userName = ref('Öğrenci')
const authToken = ref('') // JWT token; girişte doldurulur, her istekte gönderilir
const basvurularListesi = ref([])
const selectedBasvuru = ref(null)
const lang = ref('TR')

const toggleLang = () => {
  lang.value = lang.value === 'TR' ? 'EN' : 'TR'
}

const loginForm = ref({ ePosta: '', sifre: '' })
const registerForm = ref({ ad: '', soyad: '', ePosta: '', sifre: '' })

// Token'ı Authorization header'ı ile birlikte hazırlayan yardımcı fonksiyon
const authHeaders = () => ({
  'Authorization': `Bearer ${authToken.value}`
})

// DÜZELTME: adayOgrenciId/ePosta query param'larına artık gerek yok.
// Backend, kimin başvurularını göreceğini token'dan kendisi çözüyor.
const fetchBasvurular = async () => {
  if (!authToken.value) {
    basvurularListesi.value = []
    return
  }
  try {
    const response = await fetch(`${API_BASE}/basvuru/liste`, {
      headers: authHeaders()
    })
    if (response.status === 401) {
      // Token süresi dolmuş veya geçersiz -> oturumu kapat
      handleLogout()
      return
    }
    const result = await response.json()
    if (response.ok) {
      basvurularListesi.value = result.data || result || []
    } else {
      basvurularListesi.value = []
    }
  } catch (error) {
    console.error("Başvurular yüklenemedi", error)
    basvurularListesi.value = []
  }
}

const detayIncele = (item) => {
  selectedBasvuru.value = item
}

const handleBasvuruTamamlandi = () => {
  dashboardView.value = 'list'
  fetchBasvurular()
}

const handleLogin = async () => {
  try {
    const response = await fetch(`${API_BASE}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(loginForm.value)
    })
    const data = await response.json()

    if (response.ok) {
      userName.value = data.data?.ad || 'Öğrenci'
      authToken.value = data.token || ''
      localStorage.setItem(TOKEN_STORAGE_KEY, authToken.value)

      currentView.value = 'dashboard'
      dashboardView.value = 'list'
      message.value = ''
      fetchBasvurular()
    } else {
      isSuccess.value = false
      message.value = data.message || 'Giriş bilgileri hatalı!'
    }
  } catch (error) {
    isSuccess.value = false
    message.value = 'Sunucu bağlantı hatası oluştu.'
  }
}

const handleRegister = async () => {
  try {
    const response = await fetch(`${API_BASE}/auth/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(registerForm.value)
    })
    const data = await response.json()

    if (response.ok) {
      isSuccess.value = true
      message.value = 'Kayıt başarıyla oluşturuldu. Oturum açabilirsiniz.'
      authTab.value = 'login'
    } else {
      isSuccess.value = false
      message.value = data.message || 'Kayıt işlemi gerçekleştirilemedi.'
    }
  } catch (error) {
    isSuccess.value = false
    message.value = 'Sunucu bağlantı hatası oluştu.'
  }
}

const handleLogout = () => {
  currentView.value = 'auth'
  dashboardView.value = 'list'
  loginForm.value = { ePosta: '', sifre: '' }
  basvurularListesi.value = []
  authToken.value = ''
  localStorage.removeItem(TOKEN_STORAGE_KEY)
}

// YENİ: Sayfa yenilendiğinde localStorage'da token varsa, geçerliliğini
// /api/auth/me ile kontrol edip oturumu otomatik geri yükler.
// Token geçersiz/süresi dolmuşsa sessizce giriş ekranına döner.
onMounted(async () => {
  const kayitliToken = localStorage.getItem(TOKEN_STORAGE_KEY)
  if (!kayitliToken) return

  try {
    const response = await fetch(`${API_BASE}/auth/me`, {
      headers: { 'Authorization': `Bearer ${kayitliToken}` }
    })
    if (response.ok) {
      const data = await response.json()
      authToken.value = kayitliToken
      userName.value = data.data?.ad || 'Öğrenci'
      currentView.value = 'dashboard'
      dashboardView.value = 'list'
      fetchBasvurular()
    } else {
      localStorage.removeItem(TOKEN_STORAGE_KEY)
    }
  } catch (error) {
    localStorage.removeItem(TOKEN_STORAGE_KEY)
  }
})
</script>

<style>
/* Kurumsal ve Modern Tasarım Sistemi */
* { box-sizing: border-box; margin: 0; padding: 0; }
body { font-family: 'Inter', system-ui, -apple-system, sans-serif; background: #f4f6f9; min-height: 100vh; color: #1e293b; }

.lang-toggle-top { display: flex; justify-content: flex-end; margin-bottom: 10px; }
.lang-btn { background: #f1f5f9; border: 1px solid #cbd5e1; padding: 4px 8px; border-radius: 6px; font-size: 11px; font-weight: 700; cursor: pointer; color: #334155; }
.lang-selector-btn { background: #f1f5f9; border: 1px solid #cbd5e1; font-size: 12px; font-weight: 700; color: #334155; padding: 6px 12px; border-radius: 6px; cursor: pointer; }

/* Kurumsal Giriş Ekranı */
.auth-wrapper { display: flex; justify-content: center; align-items: center; min-height: 100vh; padding: 24px; background: linear-gradient(135deg, #0f172a 0%, #1e3a8a 100%); }
.auth-card { width: 100%; max-width: 460px; background: #ffffff; padding: 40px; border-radius: 16px; box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25); border: 1px solid rgba(255,255,255,0.1); }
.header-box { text-align: center; margin-bottom: 28px; }
.portal-brand { display: inline-block; background: #eff6ff; color: #1d4ed8; font-size: 11px; font-weight: 800; padding: 6px 12px; border-radius: 6px; margin-bottom: 14px; letter-spacing: 0.5px; border: 1px solid #dbeafe; }
.header-box h1 { font-size: 18px; color: #0f172a; font-weight: 700; margin-bottom: 6px; }
.header-box p { font-size: 13px; color: #64748b; font-weight: 500; }

.nav-tabs { display: flex; background: #f1f5f9; border-radius: 8px; padding: 4px; margin-bottom: 24px; }
.nav-tabs button { flex: 1; padding: 10px; border: none; background: transparent; cursor: pointer; font-weight: 600; font-size: 13px; color: #64748b; border-radius: 6px; transition: all 0.2s; }
.nav-tabs button.active { background: #ffffff; color: #1e3a8a; box-shadow: 0 2px 4px rgba(0,0,0,0.06); }

.form-content { display: flex; flex-direction: column; gap: 16px; }
.row-inputs { display: flex; gap: 12px; }
.input-field { display: flex; flex-direction: column; flex: 1; gap: 6px; }
.input-field label { font-size: 12px; font-weight: 600; color: #334155; }
.input-field input { width: 100%; padding: 11px 14px; border: 1px solid #cbd5e1; border-radius: 8px; font-size: 14px; background: #f8fafc; outline: none; transition: border-color 0.2s; }
.input-field input:focus { border-color: #2563eb; background: #fff; box-shadow: 0 0 0 3px rgba(37,99,235,0.1); }

.primary-btn { margin-top: 6px; width: 100%; padding: 12px; background: #1e3a8a; color: white; border: none; border-radius: 8px; font-size: 14px; font-weight: 600; cursor: pointer; transition: background 0.2s; }
.primary-btn:hover { background: #1e40af; }
.primary-btn.sm { width: auto; padding: 8px 16px; font-size: 13px; }

.sub-links { display: flex; justify-content: space-between; margin-top: 6px; }
.text-link { background: transparent; border: none; color: #2563eb; font-size: 12px; cursor: pointer; font-weight: 600; }
.text-link:hover { text-decoration: underline; }
.back-link { background: transparent; border: none; color: #64748b; font-size: 12px; cursor: pointer; text-align: center; margin-top: 4px; }

.alert-box { margin-top: 18px; padding: 12px; border-radius: 8px; font-size: 13px; font-weight: 500; text-align: center; }
.alert-box.success { background: #f0fdf4; color: #166534; border: 1px solid #bbf7d0; }
.alert-box.error { background: #fef2f2; color: #991b1b; border: 1px solid #fecaca; }

/* Dashboard Düzeni */
.dashboard-layout { display: flex; min-height: 100vh; background: #f8fafc; }
.sidebar { width: 280px; background: #0f172a; color: #fff; display: flex; flex-direction: column; border-right: 1px solid #1e293b; }
.sidebar-brand { padding: 24px; background: #090d16; border-bottom: 1px solid #1e293b; }
.sidebar-brand h2 { font-size: 22px; font-weight: 800; letter-spacing: 1px; color: #38bdf8; }
.sidebar-brand span { font-size: 11px; color: #94a3b8; text-transform: uppercase; letter-spacing: 0.5px; }

.sidebar-nav { padding: 20px 14px; display: flex; flex-direction: column; gap: 8px; flex: 1; }
.nav-item { display: flex; align-items: center; gap: 10px; padding: 12px 16px; color: #cbd5e1; text-decoration: none; font-size: 14px; font-weight: 500; border-radius: 8px; transition: background 0.2s; }
.nav-item:hover { background: #1e293b; color: #fff; }
.nav-group { display: flex; flex-direction: column; gap: 4px; }
.nav-item.parent { color: #f8fafc; font-weight: 600; cursor: default; }
.nav-sub-item { padding: 10px 16px 10px 42px; color: #94a3b8; text-decoration: none; font-size: 13px; border-radius: 6px; transition: all 0.2s; }
.nav-sub-item:hover { background: #1e293b; color: #fff; }
.nav-sub-item.active { background: #2563eb; color: #fff; font-weight: 600; }
.sidebar-footer { padding: 16px 24px; border-top: 1px solid #1e293b; color: #64748b; font-size: 11px; text-align: center; }

/* Üst Bar (Topbar) */
.main-content-area { flex: 1; display: flex; flex-direction: column; }
.topbar { height: 75px; background: #fff; border-bottom: 1px solid #e2e8f0; display: flex; justify-content: space-between; align-items: center; padding: 0 36px; box-shadow: 0 1px 2px 0 rgba(0,0,0,0.02); }
.welcome-text { font-size: 14px; color: #334155; }
.topbar-right { display: flex; align-items: center; gap: 24px; }
.logout-btn { background: #fef2f2; color: #dc2626; border: 1px solid #fee2e2; padding: 8px 16px; border-radius: 8px; font-size: 13px; font-weight: 600; cursor: pointer; transition: background 0.2s; }
.logout-btn:hover { background: #fee2e2; }

/* İçerik Alanı */
.content-body { padding: 36px; }
.page-header-row { display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; }
.page-title { font-size: 22px; font-weight: 700; color: #0f172a; }
.page-subtitle { font-size: 13px; color: #64748b; margin-top: 2px; }

.new-app-btn { background: #16a34a; color: white; border: none; padding: 11px 20px; border-radius: 8px; font-size: 14px; font-weight: 600; cursor: pointer; box-shadow: 0 4px 6px -1px rgba(22, 163, 74, 0.2); transition: background 0.2s; }
.new-app-btn:hover { background: #15803d; }
.new-app-btn.secondary { background: #475569; box-shadow: none; }

.guide-banner { display: flex; align-items: center; gap: 14px; background: #eff6ff; border: 1px solid #bfdbfe; color: #1e40af; padding: 16px 20px; border-radius: 10px; font-size: 13.5px; margin-bottom: 24px; }
.guide-banner a { color: #1d4ed8; font-weight: 700; text-decoration: underline; }

/* Tablo Yapısı */
.table-card { background: #fff; border-radius: 12px; border: 1px solid #e2e8f0; overflow: hidden; box-shadow: 0 1px 3px 0 rgba(0,0,0,0.05); }
.table-header-flex { display: flex; justify-content: space-between; align-items: center; padding: 20px 24px; border-bottom: 1px solid #f1f5f9; }
.table-header-flex h3 { font-size: 16px; font-weight: 700; color: #0f172a; }
.table-count { font-size: 12px; font-weight: 600; color: #64748b; background: #f1f5f9; padding: 4px 10px; border-radius: 6px; }

table { width: 100%; border-collapse: collapse; text-align: left; }
th { background: #f8fafc; padding: 14px 24px; font-size: 12px; font-weight: 700; color: #475569; border-bottom: 1px solid #e2e8f0; text-transform: uppercase; letter-spacing: 0.5px; }
td { padding: 16px 24px; font-size: 13.5px; color: #334155; border-bottom: 1px solid #f1f5f9; }
tr:hover td { background: #fafafa; }
.empty-row { text-align: center; color: #94a3b8; font-style: italic; padding: 40px; }

.badge-status { background: #e0f2fe; color: #0369a1; padding: 5px 10px; border-radius: 6px; font-size: 11.5px; font-weight: 600; }
.badge-pending { background: #fef3c7; color: #b45309; padding: 5px 10px; border-radius: 6px; font-size: 11.5px; font-weight: 600; }
.badge-success { background: #f0fdf4; color: #15803d; padding: 5px 10px; border-radius: 6px; font-size: 11.5px; font-weight: 600; }
.action-link-btn { background: #f1f5f9; border: 1px solid #cbd5e1; color: #1e293b; padding: 6px 12px; border-radius: 6px; font-size: 12px; font-weight: 600; cursor: pointer; transition: all 0.2s; }
.action-link-btn:hover { background: #0f172a; color: #fff; border-color: #0f172a; }

/* Detay Modalı */
.modal-overlay { position: fixed; top: 0; left: 0; width: 100%; height: 100%; background: rgba(15, 23, 42, 0.6); backdrop-filter: blur(4px); display: flex; justify-content: center; align-items: center; z-index: 1000; }
.modal-card.detailed-modal { background: #fff; width: 100%; max-width: 650px; border-radius: 14px; overflow: hidden; box-shadow: 0 25px 50px -12px rgba(0, 0, 0, 0.25); border: 1px solid #e2e8f0; }
.modal-header { padding: 18px 24px; background: #0f172a; color: white; display: flex; justify-content: space-between; align-items: center; }
.modal-header h3 { font-size: 16px; font-weight: 600; }
.close-modal-btn { background: transparent; border: none; color: white; font-size: 18px; cursor: pointer; }
.modal-body { padding: 24px; display: flex; flex-direction: column; gap: 16px; max-height: 65vh; overflow-y: auto; }
.modal-footer { padding: 16px 24px; background: #f8fafc; border-top: 1px solid #e2e8f0; display: flex; justify-content: flex-end; }

.detail-section { background: #f8fafc; padding: 16px; border-radius: 10px; border: 1px solid #e2e8f0; display: flex; flex-direction: column; gap: 8px; }
.detail-section h4 { font-size: 13px; font-weight: 700; color: #1e3a8a; border-bottom: 2px solid #e2e8f0; padding-bottom: 6px; margin-bottom: 4px; text-transform: uppercase; letter-spacing: 0.5px; }
.detail-section p { font-size: 13.5px; color: #334155; display: flex; justify-content: space-between; border-bottom: 1px dashed #e2e8f0; padding-bottom: 4px; }
.detail-section p strong { color: #0f172a; }

html, body { margin: 0; padding: 0; width: 100%; height: 100%; overflow-x: hidden; }
</style>