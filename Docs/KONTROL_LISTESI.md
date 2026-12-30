# Kontrol Listesi (Tüm Formlar)

Tüm `*.Designer.cs` dosyalarındaki kontroller. İsimlendirme: **tür ön eki + anlamlı İngilizce ad**.

| Ön ek | Tür | Ön ek | Tür |
|---|---|---|---|
| `frm` | Form | `pnl` | Panel |
| `lbl` | Label | `tlp` | TableLayoutPanel |
| `txt` | TextBox | `flp` | FlowLayoutPanel |
| `mtb` | MaskedTextBox | `dgv` | DataGridView |
| `btn` | Button | `col` | DataGridView kolonu |
| `cmb` | ComboBox | `num` | NumericUpDown |
| `chk` | CheckBox | `dtp` | DateTimePicker |
| `rb` | RadioButton | `cms` / `tsmi` | ContextMenuStrip / menü öğesi |

## FrmLogin  —  "Halı Saha Yönetim Sistemi - Giriş"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlLoginForm` | Panel |  | Dock=Fill |
| `lblLoginTitle` | Label | Giriş Yap |  |
| `lblLoginSubtitle` | Label | Yönetim paneline erişmek için bilgilerinizi girin. |  |
| `lblUsername` | Label | Kullanıcı Adı |  |
| `txtUsername` | TextBox |  |  |
| `lblPassword` | Label | Şifre |  |
| `txtPassword` | TextBox |  |  |
| `chkRemember` | CheckBox | Beni hatırla |  |
| `lblForgotPassword` | Label | Şifremi unuttum | Click |
| `lblError` | Label |  |  |
| `btnLogin` | Button | Giriş Yap | Click |
| `btnExit` | Button | Çıkış | Click |
| `lblDemoInfo` | Label | Demo giriş:  admin  /  admin123 |  |
| `pnlLoginBrand` | Panel |  | Dock=Left |
| `pnlPitchArt` | Panel |  | Tag=card, Paint |
| `lblBrandIcon` | Label | ⚽ | Tag=card |
| `lblBrandTitle` | Label | HALI SAHA |  |
| `lblBrandSubtitle` | Label | YÖNETİM SİSTEMİ |  |
| `lblBrandText` | Label | Rezervasyon, saha, müşteri, takım ve ödeme işlemlerinizi tek panelden kolayca yönetin. |  |
| `lblCopyright` | Label | © 2026 Halı Saha Yönetim Sistemi  •  v1.0 |  |

## FrmMain  —  "Halı Saha Yönetim Sistemi"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlContent` | Panel |  | Dock=Fill |
| `pnlTopBar` | Panel |  | Dock=Top |
| `lblPageTitle` | Label | Ana Sayfa |  |
| `lblBreadcrumb` | Label | Halı Saha  /  Ana Sayfa |  |
| `lblClock` | Label | - |  |
| `lblNotificationCount` | Label | 0 | Tag=badge |
| `btnNotifications` | Button | 🔔 | Click |
| `pnlProfile` | Panel |  | Tag=card, Click, MouseEnter, MouseLeave |
| `lblAvatar` | Label | A | Tag=badge, Click |
| `lblProfileName` | Label | Admin | Click |
| `lblProfileRole` | Label | Yönetici | Click |
| `lblProfileArrow` | Label | ▾ | Click |
| `pnlSidebar` | Panel |  | Dock=Left |
| `pnlMenuIndicator` | Panel |  |  |
| `btnLogout` | Button | 🚪   Çıkış | Dock=Bottom, Click |
| `btnSettings` | Button | ⚙   Ayarlar | Dock=Top, Click |
| `btnIncome` | Button | 📈   Gelir Takibi | Dock=Top, Click |
| `btnReports` | Button | 📊   Raporlar | Dock=Top, Click |
| `btnPayments` | Button | 💳   Ödemeler | Dock=Top, Click |
| `btnTeams` | Button | 👕   Takımlar | Dock=Top, Click |
| `btnCustomers` | Button | 👥   Müşteriler | Dock=Top, Click |
| `btnFields` | Button | ⚽   Sahalar | Dock=Top, Click |
| `btnCalendar` | Button | 🗓   Rezervasyon Takvimi | Dock=Top, Click |
| `btnReservations` | Button | 📅   Rezervasyonlar | Dock=Top, Click |
| `btnDashboard` | Button | 🏠   Ana Sayfa | Dock=Top, Click |
| `lblMenuCaption` | Label | ANA MENÜ | Dock=Top |
| `pnlLogo` | Panel |  | Dock=Top |
| `lblLogoIcon` | Label | ⚽ | Tag=card |
| `lblLogoTitle` | Label | HALI SAHA |  |
| `lblLogoSubtitle` | Label | YÖNETİM SİSTEMİ |  |
| `cmsProfile` | ContextMenuStrip |  |  |
| `tsmiProfile` | ToolStripMenuItem | 👤  Profilim | Click |
| `tsmiSettings` | ToolStripMenuItem | ⚙  Ayarlar | Click |
| `tssProfile` | ToolStripSeparator |  |  |
| `tsmiLogout` | ToolStripMenuItem | 🚪  Çıkış | Click |
| `cmsNotifications` | ContextMenuStrip |  |  |
| `timerClock` | Timer |  | Tick |

## FrmDashboard  —  "Ana Sayfa"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlBottom` | Panel |  | Dock=Fill |
| `pnlTodayCard` | Panel |  | Dock=Fill, Tag=card |
| `dgvToday` | DataGridView | Kolonlar: `colTime` (SAAT), `colField` (SAHA), `colCustomer` (MÜŞTERİ), `colTeam` (TAKIM), `colPhone` (TELEFON), `colStatus` (DURUM), `colPayment` (ÖDEME), `colAction` (İŞLEM) | Dock=Fill, CellClick |
| `pnlTodayHeader` | Panel |  | Dock=Top |
| `lblTodayTitle` | Label | 📅  Bugünkü Rezervasyonlar |  |
| `lblTodayCount` | Label | 0 kayıt |  |
| `btnViewAll` | Button | Tümünü Gör  → | Click |
| `pnlNotifications` | Panel |  | Dock=Right, Tag=card |
| `flpNotifications` | FlowLayoutPanel |  | Dock=Fill |
| `lblNotificationsTitle` | Label | 🔔  Bildirimler | Dock=Top |
| `pnlFieldSection` | Panel |  | Dock=Top |
| `tlpFieldStatus` | TableLayoutPanel |  | Dock=Fill |
| `lblFieldStatusTitle` | Label | ⚽  Saha Durumu | Dock=Top |
| `tlpStats` | TableLayoutPanel |  | Dock=Top |
| `pnlTodayReservations` | Panel |  | Dock=Fill, Hücre=0,0, Tag=card |
| `lblTodayReservationsIcon` | Label | 📅 | Tag=card |
| `lblTodayReservationsTitle` | Label | BUGÜNKÜ REZERVASYON |  |
| `lblTodayReservationsValue` | Label | 0 |  |
| `lblTodayReservationsDesc` | Label | İptaller hariç |  |
| `pnlBusyFields` | Panel |  | Dock=Fill, Hücre=1,0, Tag=card |
| `lblBusyFieldsIcon` | Label | ⚽ | Tag=card |
| `lblBusyFieldsTitle` | Label | DOLU SAHALAR |  |
| `lblBusyFieldsValue` | Label | 0 |  |
| `lblBusyFieldsDesc` | Label | Şu anda oyun oynanıyor |  |
| `pnlAvailableFields` | Panel |  | Dock=Fill, Hücre=2,0, Tag=card |
| `lblAvailableFieldsIcon` | Label | 🏟 | Tag=card |
| `lblAvailableFieldsTitle` | Label | MÜSAİT SAHALAR |  |
| `lblAvailableFieldsValue` | Label | 0 |  |
| `lblAvailableFieldsDesc` | Label | Hemen kiralanabilir |  |
| `pnlTodayIncome` | Panel |  | Dock=Fill, Hücre=3,0, Tag=card |
| `lblTodayIncomeIcon` | Label | 💰 | Tag=card |
| `lblTodayIncomeTitle` | Label | BUGÜNKÜ GELİR |  |
| `lblTodayIncomeValue` | Label | ₺0 |  |
| `lblTodayIncomeDesc` | Label | Tahsil edilen ödemeler |  |
| `pnlWelcome` | Panel |  | Dock=Top |
| `lblWelcome` | Label | Hoş Geldiniz 👋 |  |
| `lblWelcomeSubtitle` | Label | Halı Saha Yönetim Sistemi  •  İşte bugünün özeti |  |
| `btnQuickCalendar` | Button | 🗓  Takvim | Click |
| `btnNewReservation` | Button | +  Yeni Rezervasyon | Click |

## FrmReservations  —  "Rezervasyonlar"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlGridCard` | Panel |  | Dock=Fill, Tag=card |
| `dgvReservations` | DataGridView | Kolonlar: `colId` (ID), `colDate` (TARİH), `colTime` (SAAT), `colField` (SAHA), `colCustomer` (MÜŞTERİ), `colTeam` (TAKIM), `colPhone` (TELEFON), `colFee` (ÜCRET), `colPayment` (ÖDEME), `colStatus` (DURUM), `colView` (ikon), `colEdit` (ikon), `colDelete` (ikon) | Dock=Fill, CellClick, CellDoubleClick |
| `pnlGridHeader` | Panel |  | Dock=Top |
| `lblListTitle` | Label | Rezervasyon Listesi |  |
| `lblResultCount` | Label | 0 kayıt |  |
| `lblChipConfirmed` | Label | Onaylı: 0 | Tag=badge |
| `lblChipPending` | Label | Bekleyen: 0 | Tag=badge |
| `lblChipCancelled` | Label | İptal: 0 | Tag=badge |
| `pnlFilter` | Panel |  | Dock=Top, Tag=card |
| `lblDate` | Label | Tarih |  |
| `dtpDate` | DateTimePicker |  | ValueChanged |
| `lblField` | Label | Saha |  |
| `cmbField` | ComboBox |  | SelectedIndexChanged |
| `lblTime` | Label | Saat |  |
| `cmbTime` | ComboBox |  | SelectedIndexChanged |
| `lblStatus` | Label | Durum |  |
| `cmbStatus` | ComboBox |  | SelectedIndexChanged |
| `lblSearch` | Label | Müşteri Ara |  |
| `txtSearch` | TextBox |  | TextChanged |
| `btnClearFilter` | Button | ✕ | Click |
| `btnNewReservation` | Button | +  Yeni Rezervasyon | Click |

## FrmAddReservation  —  "Yeni Rezervasyon"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlBody` | Panel |  | Dock=Fill |
| `pnlFormCard` | Panel |  | Dock=Fill, Tag=card |
| `lblCustomer` | Label | Müşteri * |  |
| `cmbCustomer` | ComboBox |  | SelectedIndexChanged |
| `lblPhone` | Label | Telefon * |  |
| `mtbPhone` | MaskedTextBox |  |  |
| `lblTeam` | Label | Takım |  |
| `cmbTeam` | ComboBox |  |  |
| `lblField` | Label | Saha * |  |
| `cmbField` | ComboBox |  | SelectedIndexChanged |
| `lblDate` | Label | Tarih * |  |
| `dtpDate` | DateTimePicker |  | ValueChanged |
| `lblPaymentStatus` | Label | Ödeme Durumu |  |
| `cmbPaymentStatus` | ComboBox |  | SelectedIndexChanged |
| `lblStatus` | Label | Durum |  |
| `cmbStatus` | ComboBox |  |  |
| `lblStartTime` | Label | Başlangıç * |  |
| `cmbStartTime` | ComboBox |  | SelectedIndexChanged |
| `lblEndTime` | Label | Bitiş * |  |
| `cmbEndTime` | ComboBox |  | SelectedIndexChanged |
| `lblHourlyFee` | Label | Saatlik Ücret (₺) |  |
| `numHourlyFee` | NumericUpDown |  | ValueChanged |
| `lblTotalFee` | Label | Toplam Ücret |  |
| `txtTotalFee` | TextBox |  |  |
| `lblNote` | Label | Not |  |
| `txtNote` | TextBox |  |  |
| `pnlSummaryCard` | Panel |  | Dock=Right, Tag=card |
| `lblSummaryCaption` | Label | REZERVASYON ÖZETİ |  |
| `lblSumField` | Label | SAHA 1 |  |
| `lblSumFieldType` | Label | 7+1 Kişilik |  |
| `pnlSumLine1` | Panel |  |  |
| `lblSumDate` | Label | - |  |
| `lblSumTime` | Label | 19:00 - 20:00 |  |
| `lblSumDuration` | Label | 1 Saat |  |
| `pnlSumLine2` | Panel |  |  |
| `lblSumFeeCaption` | Label | ÜCRET |  |
| `lblSumFee` | Label | ₺750 |  |
| `lblSumPayment` | Label | Ödenmedi | Tag=badge |
| `lblSumAvailability` | Label |  |  |
| `pnlFooter` | Panel |  | Dock=Bottom |
| `lblFooterHint` | Label | * ile işaretli alanlar zorunludur. |  |
| `btnCancel` | Button | İptal | Click |
| `btnSave` | Button | ✔  Rezervasyonu Kaydet | Click |
| `pnlHeader` | Panel |  | Dock=Top |
| `lblHeaderIcon` | Label | 📅 | Tag=card |
| `lblHeaderTitle` | Label | Yeni Rezervasyon |  |
| `lblHeaderSubtitle` | Label | Bilgileri doldurun, özet sağ tarafta otomatik güncellenir. |  |

## FrmCalendar  —  "Rezervasyon Takvimi"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlCalendarCard` | Panel |  | Dock=Fill, Tag=card |
| `dgvCalendar` | DataGridView | Kolonlar: `colHour` (SAAT) | Dock=Fill, CellDoubleClick |
| `lblCalendarHint` | Label | 💡  Müsait bir hücreye çift tıklayarak o saat için hızlıca rezervasyon oluşturabilirsiniz. | Dock=Bottom |
| `pnlToolbar` | Panel |  | Dock=Top, Tag=card |
| `btnPrevDay` | Button | ◀ | Click |
| `dtpCalendarDate` | DateTimePicker |  | ValueChanged |
| `btnNextDay` | Button | ▶ | Click |
| `btnToday` | Button | Bugün | Click |
| `lblCalendarDay` | Label | - |  |
| `lblLegendAvailable` | Label | ● Müsait | Tag=badge |
| `lblLegendBusy` | Label | ● Dolu | Tag=badge |
| `lblLegendMaintenance` | Label | ● Bakımda | Tag=badge |
| `lblLegendPast` | Label | ● Geçmiş | Tag=badge |

## FrmFields  —  "Sahalar"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `flpFields` | FlowLayoutPanel |  | Dock=Fill |
| `pnlToolbar` | Panel |  | Dock=Top, Tag=card |
| `lblFieldsTitle` | Label | Tüm Sahalar |  |
| `lblFieldsSummary` | Label | - |  |
| `lblLegendAvailable` | Label | ● Müsait | Tag=badge |
| `lblLegendBusy` | Label | ● Dolu | Tag=badge |
| `lblLegendMaintenance` | Label | ● Bakımda | Tag=badge |
| `btnAddField` | Button | +  Yeni Saha | Click |

## FrmCustomers  —  "Müşteriler"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlGridCard` | Panel |  | Dock=Fill, Tag=card |
| `dgvCustomers` | DataGridView | Kolonlar: `colId` (ID), `colFullName` (AD SOYAD), `colPhone` (TELEFON), `colEmail` (E-POSTA), `colTeam` (TAKIM), `colTotalReservations` (REZ.), `colTotalSpent` (HARCAMA), `colLastReservation` (SON REZ.), `colStatus` (DURUM), `colEdit` (ikon), `colDelete` (ikon) | Dock=Fill, CellClick |
| `lblGridTitle` | Label | Müşteri Listesi | Dock=Top |
| `pnlToolbar` | Panel |  | Dock=Top, Tag=card |
| `lblSearchIcon` | Label | 🔍 |  |
| `txtSearch` | TextBox |  | TextChanged |
| `cmbStatusFilter` | ComboBox |  | SelectedIndexChanged |
| `lblCustomerCount` | Label | 0 müşteri |  |
| `btnNewCustomer` | Button | +  Yeni Müşteri | Click |

## FrmAddCustomer  —  "Yeni Müşteri"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlBody` | Panel |  | Dock=Fill |
| `lblFullName` | Label | Ad Soyad * |  |
| `txtFullName` | TextBox |  |  |
| `lblPhone` | Label | Telefon * |  |
| `mtbPhone` | MaskedTextBox |  |  |
| `lblEmail` | Label | E-posta |  |
| `txtEmail` | TextBox |  |  |
| `lblTeam` | Label | Takım |  |
| `cmbTeam` | ComboBox |  |  |
| `chkActive` | CheckBox | Aktif müşteri |  |
| `lblInfo` | Label | Müşteri, SQL Server veritabanındaki Musteriler tablosuna kaydedilir. |  |
| `pnlFooter` | Panel |  | Dock=Bottom |
| `lblFooterHint` | Label | * ile işaretli alanlar zorunludur. |  |
| `btnCancel` | Button | İptal | Click |
| `btnSave` | Button | ✔  Kaydet | Click |
| `pnlHeader` | Panel |  | Dock=Top |
| `lblHeaderIcon` | Label | 👤 | Tag=card |
| `lblHeaderTitle` | Label | Yeni Müşteri |  |
| `lblHeaderSubtitle` | Label | Müşteri bilgilerini girin. |  |

## FrmTeams  —  "Takımlar"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `flpTeams` | FlowLayoutPanel |  | Dock=Fill |
| `pnlToolbar` | Panel |  | Dock=Top, Tag=card |
| `lblSearchIcon` | Label | 🔍 |  |
| `txtSearch` | TextBox |  | TextChanged |
| `lblSort` | Label | Sırala: |  |
| `cmbSort` | ComboBox |  | SelectedIndexChanged |
| `lblTeamCount` | Label | 0 takım |  |
| `btnNewTeam` | Button | +  Yeni Takım | Click |

## FrmPayments  —  "Ödemeler"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlGridCard` | Panel |  | Dock=Fill, Tag=card |
| `dgvPayments` | DataGridView | Kolonlar: `colTransactionNo` (İŞLEM NO), `colDate` (TARİH), `colCustomer` (MÜŞTERİ), `colReservation` (REZERVASYON), `colAmount` (TUTAR), `colMethod` (ÖDEME YÖNTEMİ), `colStatus` (DURUM), `colAction` (ikon) | Dock=Fill, CellClick |
| `lblGridTitle` | Label | Ödeme Hareketleri | Dock=Top |
| `pnlFilter` | Panel |  | Dock=Top, Tag=card |
| `lblSearchIcon` | Label | 🔍 |  |
| `txtSearch` | TextBox |  | TextChanged |
| `cmbMethod` | ComboBox |  | SelectedIndexChanged |
| `cmbStatus` | ComboBox |  | SelectedIndexChanged |
| `lblPaymentCount` | Label | 0 işlem |  |
| `btnExport` | Button | 📥  Dışa Aktar (CSV) | Click |
| `tlpStats` | TableLayoutPanel |  | Dock=Top |
| `pnlTodayPayment` | Panel |  | Dock=Fill, Hücre=0,0, Tag=card |
| `lblTodayPaymentIcon` | Label | 💳 | Tag=card |
| `lblTodayPaymentTitle` | Label | BUGÜNKÜ ÖDEME |  |
| `lblTodayPaymentValue` | Label | ₺0 |  |
| `lblTodayPaymentDesc` | Label | Bugün tahsil edilen |  |
| `pnlPendingPayment` | Panel |  | Dock=Fill, Hücre=1,0, Tag=card |
| `lblPendingPaymentIcon` | Label | ⏳ | Tag=card |
| `lblPendingPaymentTitle` | Label | BEKLEYEN ÖDEME |  |
| `lblPendingPaymentValue` | Label | ₺0 |  |
| `lblPendingPaymentDesc` | Label | Tahsil edilmeyi bekliyor |  |
| `pnlMonthlyIncome` | Panel |  | Dock=Fill, Hücre=2,0, Tag=card |
| `lblMonthlyIncomeIcon` | Label | 📈 | Tag=card |
| `lblMonthlyIncomeTitle` | Label | AYLIK GELİR |  |
| `lblMonthlyIncomeValue` | Label | ₺0 |  |
| `lblMonthlyIncomeDesc` | Label | Bu ay tahsil edilen |  |
| `pnlTransactionCount` | Panel |  | Dock=Fill, Hücre=3,0, Tag=card |
| `lblTransactionCountIcon` | Label | 🧾 | Tag=card |
| `lblTransactionCountTitle` | Label | İŞLEM SAYISI |  |
| `lblTransactionCountValue` | Label | 0 |  |
| `lblTransactionCountDesc` | Label | Bu ayki ödeme hareketi |  |

## FrmReports  —  "Raporlar"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `tlpCharts` | TableLayoutPanel |  | Dock=Fill |
| `pnlChartDailyCard` | Panel |  | Dock=Fill, Hücre=0,0, Tag=card |
| `pnlChartDailyCanvas` | Panel |  | Dock=Fill, Paint, Resize |
| `lblChartDailyTitle` | Label | 📊  Günlük Rezervasyon Sayısı | Dock=Top |
| `pnlChartUsageCard` | Panel |  | Dock=Fill, Hücre=1,0, Tag=card |
| `pnlChartUsageCanvas` | Panel |  | Dock=Fill, Paint, Resize |
| `lblChartUsageTitle` | Label | 📊  Saha Kullanım Oranı | Dock=Top |
| `pnlChartIncomeCard` | Panel |  | Dock=Fill, Hücre=0,1, Tag=card |
| `pnlChartIncomeCanvas` | Panel |  | Dock=Fill, Paint, Resize |
| `lblChartIncomeTitle` | Label | 📈  Gelir Grafiği | Dock=Top |
| `tlpStats` | TableLayoutPanel |  | Dock=Top |
| `pnlTotalReservations` | Panel |  | Dock=Fill, Hücre=0,0, Tag=card |
| `lblTotalReservationsIcon` | Label | 📅 | Tag=card |
| `lblTotalReservationsTitle` | Label | TOPLAM REZERVASYON |  |
| `lblTotalReservationsValue` | Label | 0 |  |
| `lblTotalReservationsDesc` | Label | Seçili tarih aralığında |  |
| `pnlTotalIncome` | Panel |  | Dock=Fill, Hücre=1,0, Tag=card |
| `lblTotalIncomeIcon` | Label | 💰 | Tag=card |
| `lblTotalIncomeTitle` | Label | TOPLAM GELİR |  |
| `lblTotalIncomeValue` | Label | ₺0 |  |
| `lblTotalIncomeDesc` | Label | Ödenmiş rezervasyonlar |  |
| `pnlAverageFee` | Panel |  | Dock=Fill, Hücre=2,0, Tag=card |
| `lblAverageFeeIcon` | Label | 🧮 | Tag=card |
| `lblAverageFeeTitle` | Label | ORTALAMA ÜCRET |  |
| `lblAverageFeeValue` | Label | ₺0 |  |
| `lblAverageFeeDesc` | Label | Rezervasyon başına |  |
| `pnlTopField` | Panel |  | Dock=Fill, Hücre=3,0, Tag=card |
| `lblTopFieldIcon` | Label | 🏆 | Tag=card |
| `lblTopFieldTitle` | Label | EN ÇOK KULLANILAN |  |
| `lblTopFieldValue` | Label | - |  |
| `lblTopFieldDesc` | Label | Saha |  |
| `pnlFilter` | Panel |  | Dock=Top, Tag=card |
| `lblStartDate` | Label | Başlangıç Tarihi |  |
| `dtpStart` | DateTimePicker |  |  |
| `lblEndDate` | Label | Bitiş Tarihi |  |
| `dtpEnd` | DateTimePicker |  |  |
| `lblField` | Label | Saha |  |
| `cmbField` | ComboBox |  |  |
| `lblMethod` | Label | Ödeme Yöntemi |  |
| `cmbMethod` | ComboBox |  |  |
| `btnApply` | Button | Uygula | Click |
| `btnExportReport` | Button | 📥  Rapor Al (CSV) | Click |

## FrmIncome  —  "Gelir Takibi"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlBottom` | Panel |  | Dock=Fill |
| `pnlIncomeChartCard` | Panel |  | Dock=Fill, Tag=card |
| `pnlIncomeCanvas` | Panel |  | Dock=Fill, Paint, Resize |
| `lblIncomeChartTitle` | Label | 📈  Gelir Grafiği | Dock=Top |
| `pnlIncomeTableCard` | Panel |  | Dock=Right, Tag=card |
| `dgvIncome` | DataGridView | Kolonlar: `colPeriod` (DÖNEM), `colCount` (REZ.), `colPaid` (ÖDENEN), `colPendingAmount` (BEKLEYEN), `colCancelled` (İPTAL) | Dock=Fill |
| `lblIncomeTableTitle` | Label | 🧾  Dönem Detayı | Dock=Top |
| `tlpStats` | TableLayoutPanel |  | Dock=Top |
| `pnlTotalIncome` | Panel |  | Dock=Fill, Hücre=0,0, Tag=card |
| `lblTotalIncomeIcon` | Label | 💰 | Tag=card |
| `lblTotalIncomeTitle` | Label | TOPLAM GELİR |  |
| `lblTotalIncomeValue` | Label | ₺0 |  |
| `lblTotalIncomeDesc` | Label | İptaller hariç tüm rezervasyonlar |  |
| `pnlPaid` | Panel |  | Dock=Fill, Hücre=1,0, Tag=card |
| `lblPaidIcon` | Label | ✅ | Tag=card |
| `lblPaidTitle` | Label | ÖDENEN |  |
| `lblPaidValue` | Label | ₺0 |  |
| `lblPaidDesc` | Label | Tahsil edildi |  |
| `pnlPending` | Panel |  | Dock=Fill, Hücre=2,0, Tag=card |
| `lblPendingIcon` | Label | ⏳ | Tag=card |
| `lblPendingTitle` | Label | BEKLEYEN |  |
| `lblPendingValue` | Label | ₺0 |  |
| `lblPendingDesc` | Label | Henüz ödenmedi |  |
| `pnlCancelled` | Panel |  | Dock=Fill, Hücre=3,0, Tag=card |
| `lblCancelledIcon` | Label | ❌ | Tag=card |
| `lblCancelledTitle` | Label | İPTAL EDİLEN |  |
| `lblCancelledValue` | Label | 0 |  |
| `lblCancelledDesc` | Label | rezervasyon |  |
| `pnlPeriod` | Panel |  | Dock=Top, Tag=card |
| `rbDaily` | RadioButton | Günlük | CheckedChanged |
| `rbWeekly` | RadioButton | Haftalık | CheckedChanged |
| `rbMonthly` | RadioButton | Aylık | CheckedChanged |
| `rbYearly` | RadioButton | Yıllık | CheckedChanged |
| `lblPeriodRange` | Label | - |  |
| `btnExport` | Button | 📥  Dışa Aktar (CSV) | Click |

## FrmSettings  —  "Ayarlar"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `tlpSettings` | TableLayoutPanel |  | Dock=Fill |
| `pnlBusinessCard` | Panel |  | Dock=Fill, Hücre=0,0, Tag=card |
| `lblBusinessTitle` | Label | 🏢  İşletme Bilgileri |  |
| `lblBusinessName` | Label | İşletme Adı |  |
| `txtBusinessName` | TextBox |  |  |
| `lblPhone` | Label | Telefon |  |
| `txtPhone` | TextBox |  |  |
| `lblEmail` | Label | E-posta |  |
| `txtEmail` | TextBox |  |  |
| `lblAddress` | Label | Adres |  |
| `txtAddress` | TextBox |  |  |
| `pnlHoursCard` | Panel |  | Dock=Fill, Hücre=1,0, Tag=card |
| `lblHoursTitle` | Label | 🕒  Çalışma Saatleri |  |
| `lblOpenTime` | Label | Açılış Saati |  |
| `cmbOpenTime` | ComboBox |  | SelectedIndexChanged |
| `lblCloseTime` | Label | Kapanış Saati |  |
| `cmbCloseTime` | ComboBox |  | SelectedIndexChanged |
| `chkOpenWeekends` | CheckBox | Hafta sonu açık |  |
| `chkHolidayOpen` | CheckBox | Resmi tatillerde açık |  |
| `lblSlotDuration` | Label | Rezervasyon Süresi |  |
| `cmbSlotDuration` | ComboBox |  |  |
| `lblHoursInfo` | Label | - |  |
| `pnlPricesCard` | Panel |  | Dock=Fill, Hücre=0,1, Tag=card |
| `lblPricesTitle` | Label | 💰  Saha Ücretleri |  |
| `dgvFieldPrices` | DataGridView | Kolonlar: `colFieldName` (SAHA), `colFieldType` (TİP), `colDayPrice` (GÜNDÜZ (₺)), `colNightPrice` (AKŞAM (₺)) |  |
| `pnlNotifyCard` | Panel |  | Dock=Fill, Hücre=1,1, Tag=card |
| `lblNotifyTitle` | Label | 🔔  Bildirim Ayarları |  |
| `chkNotifyNewReservation` | CheckBox | Yeni rezervasyon bildirimi |  |
| `chkNotifyPayment` | CheckBox | Bekleyen ödeme bildirimi |  |
| `chkNotifyMaintenance` | CheckBox | Saha bakım bildirimi |  |
| `chkSmsReminder` | CheckBox | Müşterilere SMS hatırlatma (ileride) |  |
| `lblReminder` | Label | Hatırlatma süresi (dakika) |  |
| `numReminderMinutes` | NumericUpDown |  |  |
| `pnlFooter` | Panel |  | Dock=Bottom, Tag=card |
| `lblSettingsInfo` | Label | ℹ  Ayarlar SQL Server veritabanındaki Ayarlar tablosuna kaydedilir. |  |
| `btnResetSettings` | Button | Varsayılana Dön | Click |
| `btnSaveSettings` | Button | 💾  Kaydet | Click |

## FrmProfile  —  "Profilim"

| Kontrol | Tür | Metin / Görev | Dock / Olay |
|---|---|---|---|
| `pnlProfileCard` | Panel |  | Tag=card |
| `pnlProfileBanner` | Panel |  |  |
| `lblBannerText` | Label | Kullanıcı Profili |  |
| `lblAvatar` | Label | A | Tag=badge |
| `lblProfileName` | Label | Admin |  |
| `lblProfileRole` | Label | Yönetici |  |
| `lblUsername` | Label | Kullanıcı Adı |  |
| `txtUsername` | TextBox |  |  |
| `lblFullName` | Label | Ad Soyad |  |
| `txtFullName` | TextBox |  |  |
| `lblEmail` | Label | E-posta |  |
| `txtEmail` | TextBox |  |  |
| `lblPhone` | Label | Telefon |  |
| `txtPhone` | TextBox |  |  |
| `lblPasswordTitle` | Label | 🔒  Şifre Değiştir |  |
| `lblCurrentPassword` | Label | Mevcut Şifre |  |
| `txtCurrentPassword` | TextBox |  |  |
| `lblNewPassword` | Label | Yeni Şifre |  |
| `txtNewPassword` | TextBox |  |  |
| `lblNewPasswordRepeat` | Label | Yeni Şifre (Tekrar) |  |
| `txtNewPasswordRepeat` | TextBox |  |  |
| `btnSaveProfile` | Button | 💾  Bilgilerimi Kaydet | Click |
| `pnlActivityCard` | Panel |  | Tag=card |
| `flpActivity` | FlowLayoutPanel |  | Dock=Fill |
| `lblActivityTitle` | Label | 🕒  Son Aktiviteler | Dock=Top |

## FrmAddField  —  "Yeni Saha"

| Kontrol | Tür | Metin |
|---|---|---|
| `pnlBody` | Panel |  |
| `lblFieldName` | Label | Saha Adı * |
| `txtFieldName` | TextBox |  |
| `lblFieldType` | Label | Saha Tipi * |
| `cmbFieldType` | ComboBox |  |
| `lblDayPrice` | Label | Gündüz Ücreti (₺) * |
| `numDayPrice` | NumericUpDown |  |
| `lblNightPrice` | Label | Akşam Ücreti (₺) * |
| `numNightPrice` | NumericUpDown |  |
| `lblDescription` | Label | Açıklama |
| `txtDescription` | TextBox |  |
| `chkIndoor` | CheckBox | Kapalı saha |
| `chkLighting` | CheckBox | Işıklandırma var |
| `chkMaintenance` | CheckBox | Bakımda |
| `pnlFooter` | Panel |  |
| `pnlFooterLine` | Panel |  |
| `lblFooterHint` | Label | * ile işaretli alanlar zorunludur. |
| `btnCancel` | Button | İptal |
| `btnSave` | Button | ✔  Kaydet |
| `pnlHeader` | Panel |  |
| `lblHeaderIcon` | Label | 🏟 |
| `lblHeaderTitle` | Label | Yeni Saha |
| `lblHeaderSubtitle` | Label | Saha bilgilerini girin. |

## FrmAddTeam  —  "Yeni Takım"

| Kontrol | Tür | Metin |
|---|---|---|
| `pnlBody` | Panel |  |
| `lblTeamName` | Label | Takım Adı * |
| `txtTeamName` | TextBox |  |
| `lblCaptain` | Label | Kaptan * |
| `txtCaptain` | TextBox |  |
| `lblPhone` | Label | Kaptan Telefonu * |
| `mtbPhone` | MaskedTextBox |  |
| `lblPlayers` | Label | Oyuncu Sayısı |
| `numPlayers` | NumericUpDown |  |
| `lblJersey` | Label | Forma Rengi |
| `cmbJersey` | ComboBox |  |
| `pnlFooter` | Panel |  |
| `pnlFooterLine` | Panel |  |
| `lblFooterHint` | Label | * ile işaretli alanlar zorunludur. |
| `btnCancel` | Button | İptal |
| `btnSave` | Button | ✔  Kaydet |
| `pnlHeader` | Panel |  |
| `lblHeaderIcon` | Label | 👥 |
| `lblHeaderTitle` | Label | Yeni Takım |
| `lblHeaderSubtitle` | Label | Takım bilgilerini girin. |

