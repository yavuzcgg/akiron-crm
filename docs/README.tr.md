# Akiron CRM

[English](../README.md)

Ajanslar için iş yönetimi ve ön muhasebe platformu — Türkiye'ye göre.

**Müşteri → Teklif → Sözleşme → İş Emri → Fatura**, her aşamada tahsilat (kapora, taksit, fatura ödemesi) ve hepsini tek akışta gösteren müşteri zaman çizelgesi; üstüne WhatsApp/e-posta iletişimi, müşteri portalı ve içerik takvimi. Önce dijital/reklam ajansları, sonra genel KOBİ (stok, satın alma, araç/demirbaş, Logo/Bay.t entegrasyonu).

**Stack:** ASP.NET Core 10 (modüler monolit) · Next.js · PostgreSQL

> Durum: Müşteri, iş takibi, satış, tahsilat, müşteri portalı ve içerik takvimi çalışıyor (yol haritasında Faz 1–4). Kartla ödeme, WhatsApp ve gerçek SMS sağlayıcısı henüz bağlı değil; e-Fatura Faz 5'te. Üretime hazır değildir.

## Ekranlar

| Panel | Ekip |
| --- | --- |
| ![Panel: başlarken listesi, etkinlik akışı, dosyalar](screenshots/dashboard.png) | ![Ekip ve davetler](screenshots/team.png) |
| ![Giriş ekranı](screenshots/login.png) | ![Koyu tema](screenshots/dashboard-dark.png) |

Tasarım sistemi: [design-system/akiron-crm/MASTER.md](../design-system/akiron-crm/MASTER.md).

## Belgeler

| Belge | İçerik |
| --- | --- |
| [PLAN.md](PLAN.md) | Ürün tezi, ilkeler, 8 fazlık yol haritası, Sprint 1 görevleri |
| [MODULES.md](MODULES.md) | Modül kataloğu: kapsam, bağımlılık, faz |
| [INTEGRATIONS.md](INTEGRATIONS.md) | Sağlayıcı planı (PayTR, WhatsApp, e-Fatura, Meta, Logo…) ve idari checklist |
| [adr/](adr/README.md) | Mimari kararlar |
| [AGENTS.md](../AGENTS.md) | Geliştirme kuralları (insan ve ajan için) |

## Yapı

```text
backend/    ASP.NET Core Web API — modüler monolit (BuildingBlocks, Modules/*, Akiron.Api)
frontend/   Next.js (App Router, TypeScript, Tailwind, shadcn/ui)
docs/       Plan, modül kataloğu, entegrasyonlar, ADR'ler
```

## Başlangıç

Gereksinimler: .NET SDK 10, Node.js 22+, Docker

```bash
# Postgres (5434), MinIO dosya deposu (9010, konsol 9011), Mailpit e-posta kutusu (http://localhost:8026)
docker compose up -d

# Backend (http://localhost:5080 — API belgesi /scalar); ilk açılışta migration'lar uygulanır
dotnet run --project backend/src/Akiron.Api

# Frontend (http://localhost:3100)
cd frontend
npm install
npm run dev
```

`http://localhost:3100/register` adresinden bir ajans oluşturup giriş yapabilirsiniz.

## Lisans

Henüz lisanslanmadı. Tüm hakları saklıdır.
