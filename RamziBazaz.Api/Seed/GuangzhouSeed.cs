using Microsoft.EntityFrameworkCore;
using RamziBazaz.Core.Entities;
using RamziBazaz.Core.Enums;
using RamziBazaz.Infrastructure.Data;

namespace RamziBazaz.Api.Seed;

public static class GuangzhouSeed
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Use a transaction for safety
        await using var tx = await db.Database.BeginTransactionAsync();

        // 1) Ensure City exists
        var city = await db.Cities
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.Slug == "guangzhou");

        if (city == null)
        {
            city = new City
            {
                Id = Guid.NewGuid(),
                Slug = "guangzhou",
                NameEn = "Guangzhou",
                NameAr = "قوانغتشو",
                NameKu = "گوانگژۆ",
                Description = "China trade hub city (seed).",
                IsDeleted = false
            };

            db.Cities.Add(city);
            await db.SaveChangesAsync();
        }

        // 2) Ensure Pages + Blocks
        // Helper: create page if missing
        async Task<ContentPage> EnsurePageAsync(string section, string slug, string titleEn, string titleAr, string titleKu)
        {
            var p = await db.ContentPages.FirstOrDefaultAsync(x =>
                !x.IsDeleted && x.CityId == city.Id && x.Section == section && x.Slug == slug);

            if (p != null) return p;

            p = new ContentPage
            {
                Id = Guid.NewGuid(),
                CityId = city.Id,
                Section = section,
                Slug = slug,

                TitleEn = titleEn,
                TitleAr = titleAr,
                TitleKu = titleKu,

                // If you have these fields:
                IsPublished = true,
                SortOrder = 0,

                // optional body can be empty because blocks will carry the structure
                BodyEn = "",
                BodyAr = "",
                BodyKu = "",

                IsDeleted = false
            };

            db.ContentPages.Add(p);
            await db.SaveChangesAsync();
            return p;
        }

        // Helper: ensure blocks exist for a page (idempotent by a "seedKey" in JsonEn)
        async Task EnsureBlockAsync(ContentPage page, ContentBlockType type, int sortOrder,
            string? titleEn, string? titleAr, string? titleKu,
            string jsonEn, string jsonAr, string jsonKu)
        {
            // seedKey prevents duplicates reliably even if you change sort orders later
            // We'll require jsonEn contains "seedKey":"...".
            if (!jsonEn.Contains("\"seedKey\"", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Seed JSON must contain seedKey.");

            // Extract the seedKey quickly (simple approach)
            var keyStart = jsonEn.IndexOf("\"seedKey\"", StringComparison.OrdinalIgnoreCase);
            var keySnippet = jsonEn.Substring(keyStart, Math.Min(120, jsonEn.Length - keyStart));

            // Find if block already exists by seedKey in JsonEn for this page
            var seedKeyIndex = jsonEn.IndexOf("\"seedKey\"", StringComparison.OrdinalIgnoreCase);
            string? seedKeyValue = null;
            if (seedKeyIndex >= 0)
            {
                var afterKey = jsonEn.Substring(seedKeyIndex);
                var colonIndex = afterKey.IndexOf(':');
                if (colonIndex >= 0)
                {
                    var quoteStart = afterKey.IndexOf('\"', colonIndex);
                    if (quoteStart >= 0)
                    {
                        var quoteEnd = afterKey.IndexOf('\"', quoteStart + 1);
                        if (quoteEnd > quoteStart)
                        {
                            seedKeyValue = afterKey.Substring(quoteStart + 1, quoteEnd - quoteStart - 1);
                        }
                    }
                }
            }

            if (string.IsNullOrEmpty(seedKeyValue))
                throw new InvalidOperationException("Seed JSON must contain seedKey.");

            var exists = await db.ContentBlocks.AnyAsync(b =>
                !b.IsDeleted &&
                b.PageId == page.Id &&
                b.BlockType == type &&
                b.JsonEn.Contains($"\"seedKey\":\"{seedKeyValue}\"")); // crude but effective

            if (exists) return;

            var block = new ContentBlock
            {
                Id = Guid.NewGuid(),
                PageId = page.Id,
                BlockType = type,
                SortOrder = sortOrder,
                IsEnabled = true,

                TitleEn = titleEn,
                TitleAr = titleAr,
                TitleKu = titleKu,

                JsonEn = jsonEn,
                JsonAr = jsonAr,
                JsonKu = jsonKu,

                IsDeleted = false
            };

            db.ContentBlocks.Add(block);
            await db.SaveChangesAsync();
        }

        // =========================
        // Pages
        // =========================
        var overview = await EnsurePageAsync(
            section: "Overview",
            slug: "overview",
            titleEn: "Guangzhou Overview",
            titleAr: "نظرة عامة على قوانغتشو",
            titleKu: "پێناسەی گوانگژۆ");

        var visa = await EnsurePageAsync(
            section: "PreTravel",
            slug: "pretravel-visa",
            titleEn: "China Visa Guide",
            titleAr: "دليل تأشيرة الصين",
            titleKu: "ڕێنمای ڤیزای چین");

        var airport = await EnsurePageAsync(
            section: "Airport",
            slug: "airport-arrival",
            titleEn: "Arrival at Guangzhou Airport",
            titleAr: "الوصول إلى مطار قوانغتشو",
            titleKu: "گەیشتن بە فڕۆکەخانەی گوانگژۆ");

        var transport = await EnsurePageAsync(
            section: "Transportation",
            slug: "transportation",
            titleEn: "Transportation in Guangzhou",
            titleAr: "المواصلات في قوانغتشو",
            titleKu: "گواستنەوە لە گوانگژۆ");

        var markets = await EnsurePageAsync(
            section: "Markets",
            slug: "markets-intro",
            titleEn: "Markets Guide",
            titleAr: "دليل الأسواق",
            titleKu: "ڕێنمای بازاڕەکان");

        var hotels = await EnsurePageAsync(
            section: "Hotels",
            slug: "hotels-intro",
            titleEn: "Hotels Guide",
            titleAr: "دليل الفنادق",
            titleKu: "ڕێنمای هۆتێلەکان");

        var shipping = await EnsurePageAsync(
            section: "Shipping",
            slug: "shipping-basics",
            titleEn: "Shipping Basics",
            titleAr: "أساسيات الشحن",
            titleKu: "بنەمای ناردن");

        // =========================
        // Blocks: OVERVIEW
        // =========================
        await EnsureBlockAsync(
            overview, ContentBlockType.Alert, 10,
            titleEn: "Tip", titleAr: "نصيحة", titleKu: "ئامۆژگاری",
            jsonEn: "{ \"seedKey\":\"gz_overview_alert\", \"style\":\"info\", \"text\":\"Guangzhou is a major trade city with excellent logistics and markets.\" }",
            jsonAr: "{ \"seedKey\":\"gz_overview_alert\", \"style\":\"info\", \"text\":\"قوانغتشو مدينة تجارية كبيرة مع أسواق وخدمات لوجستية قوية.\" }",
            jsonKu: "{ \"seedKey\":\"gz_overview_alert\", \"style\":\"info\", \"text\":\"گوانگژۆ شارێکی بازرگانی گەورەیە بە بازاڕ و لۆجستیکی بەهێز.\" }"
        );

        await EnsureBlockAsync(
            overview, ContentBlockType.Checklist, 20,
            titleEn: "Good to know", titleAr: "معلومة مهمة", titleKu: "زانیاری گرنگ",
            jsonEn: "{ \"seedKey\":\"gz_overview_checklist\", \"items\":[\"Best season: Spring/Autumn\",\"Carry WeChat/Alipay\",\"Use Metro for fast travel\"] }",
            jsonAr: "{ \"seedKey\":\"gz_overview_checklist\", \"items\":[\"أفضل موسم: الربيع/الخريف\",\"استخدم WeChat/Alipay\",\"استخدم المترو للتنقل السريع\"] }",
            jsonKu: "{ \"seedKey\":\"gz_overview_checklist\", \"items\":[\"باشترین وەرز: بەهار/پاییز\",\"WeChat/Alipay بەکاربهێنە\",\"مەترۆ باشترینە بۆ گەشت\"] }"
        );

        // =========================
        // Blocks: VISA
        // =========================
        await EnsureBlockAsync(
            visa, ContentBlockType.Alert, 10,
            titleEn: "Important", titleAr: "مهم", titleKu: "گرنگ",
            jsonEn: "{ \"seedKey\":\"gz_visa_alert\", \"style\":\"warning\", \"text\":\"Passport must be valid for at least 6 months. Requirements vary by nationality.\" }",
            jsonAr: "{ \"seedKey\":\"gz_visa_alert\", \"style\":\"warning\", \"text\":\"يجب أن يكون جواز السفر صالحًا لمدة 6 أشهر على الأقل. المتطلبات تختلف حسب الجنسية.\" }",
            jsonKu: "{ \"seedKey\":\"gz_visa_alert\", \"style\":\"warning\", \"text\":\"پاسپۆرت دەبێت بەلایەنی کەم ٦ مانگ بەردەوام بێت. پێداویستییەکان بە پێی نەتەوە دەگۆڕێن.\" }"
        );

        await EnsureBlockAsync(
            visa, ContentBlockType.Table, 20,
            titleEn: "Visa types (example)", titleAr: "أنواع التأشيرات (مثال)", titleKu: "جۆرەکانی ڤیزا (نمونە)",
            jsonEn: "{ \"seedKey\":\"gz_visa_table\", \"headers\":[\"Type\",\"Duration\",\"Notes\"], \"rows\":[[\"Tourist (L)\",\"30 days\",\"Single entry\"],[\"Business (M)\",\"30-90 days\",\"Invitation required\"],[\"Transit (G)\",\"72 hours\",\"Airport only\"]] }",
            jsonAr: "{ \"seedKey\":\"gz_visa_table\", \"headers\":[\"النوع\",\"المدة\",\"ملاحظات\"], \"rows\":[[\"سياحية (L)\",\"30 يوم\",\"دخول واحد\"],[\"تجارية (M)\",\"30-90 يوم\",\"تتطلب دعوة\"],[\"ترانزيت (G)\",\"72 ساعة\",\"المطار فقط\"]] }",
            jsonKu: "{ \"seedKey\":\"gz_visa_table\", \"headers\":[\"جۆر\",\"ماوە\",\"تێبینی\"], \"rows\":[[\"گەشتیاری (L)\",\"٣٠ ڕۆژ\",\"یەک جار چوونەژوور\"],[\"بازرگانی (M)\",\"٣٠-٩٠ ڕۆژ\",\"نامەی بانگهێشت پێویستە\"],[\"ترانزیت (G)\",\"٧٢ کاتژمێر\",\"تەنها فڕۆکەخانە\"]] }"
        );

        await EnsureBlockAsync(
            visa, ContentBlockType.Checklist, 30,
            titleEn: "Document checklist", titleAr: "قائمة المستندات", titleKu: "لیستی بەڵگەنامەکان",
            jsonEn: "{ \"seedKey\":\"gz_visa_checklist\", \"items\":[\"Passport valid 6 months\",\"Photo (white background)\",\"Application form\",\"Invitation letter (for business)\",\"Hotel booking (if required)\"] }",
            jsonAr: "{ \"seedKey\":\"gz_visa_checklist\", \"items\":[\"جواز صالح 6 أشهر\",\"صورة بخلفية بيضاء\",\"استمارة الطلب\",\"خطاب دعوة (للتجارية)\",\"حجز فندق (إذا طُلب)\"] }",
            jsonKu: "{ \"seedKey\":\"gz_visa_checklist\", \"items\":[\"پاسپۆرت ٦ مانگ\",\"وێنە (پاشبنەمای سپی)\",\"فۆرمی داواکاری\",\"نامەی بانگهێشت (بۆ بازرگانی)\",\"حجزی هۆتێل (ئەگەر پێویست بوو)\"] }"
        );

        await EnsureBlockAsync(
            visa, ContentBlockType.Steps, 40,
            titleEn: "Application steps", titleAr: "خطوات التقديم", titleKu: "هەنگاوەکانی داواکاری",
            jsonEn: "{ \"seedKey\":\"gz_visa_steps\", \"steps\":[{\"title\":\"Prepare documents\",\"text\":\"Collect passport, photo, and required supporting documents.\"},{\"title\":\"Submit application\",\"text\":\"Submit at the Visa Center/Embassy based on your country.\"},{\"title\":\"Collect visa\",\"text\":\"Processing time varies (often 4–7 working days).\"}] }",
            jsonAr: "{ \"seedKey\":\"gz_visa_steps\", \"steps\":[{\"title\":\"تجهيز المستندات\",\"text\":\"جهّز الجواز والصورة والمستندات المطلوبة.\"},{\"title\":\"تقديم الطلب\",\"text\":\"قدّم في مركز التأشيرات/السفارة حسب بلدك.\"},{\"title\":\"استلام التأشيرة\",\"text\":\"مدة المعالجة تختلف (غالبًا 4–7 أيام عمل).\"}] }",
            jsonKu: "{ \"seedKey\":\"gz_visa_steps\", \"steps\":[{\"title\":\"ئامادەکردنی بەڵگەنامە\",\"text\":\"پاسپۆرت و وێنە و بەڵگەنامە پێویستەکان کۆبکە.\"},{\"title\":\"ناردنی داواکاری\",\"text\":\"لە ویزاسەنتەر/سفارت بەپێی وڵاتت پێشکەش بکە.\"},{\"title\":\"وەرگرتنی ڤیزا\",\"text\":\"ماوەی پرۆسەکە جیاوازە (زۆرجار ٤–٧ ڕۆژی کار).\"}] }"
        );

        // =========================
        // Blocks: AIRPORT
        // =========================
        await EnsureBlockAsync(
            airport, ContentBlockType.Alert, 10,
            titleEn: "Arrival tip", titleAr: "نصيحة الوصول", titleKu: "ئامۆژگاری گەیشتن",
            jsonEn: "{ \"seedKey\":\"gz_airport_alert\", \"style\":\"info\", \"text\":\"Keep your hotel address in Chinese to show taxi/DiDi drivers.\" }",
            jsonAr: "{ \"seedKey\":\"gz_airport_alert\", \"style\":\"info\", \"text\":\"احتفظ بعنوان الفندق باللغة الصينية لعرضه على سائق التاكسي/ديدي.\" }",
            jsonKu: "{ \"seedKey\":\"gz_airport_alert\", \"style\":\"info\", \"text\":\"ناونیشانی هۆتێلەکەت بە چینی هەڵبگرە بۆ پیشاندانی بە شۆفێری تەکسی/DiDi.\" }"
        );

        await EnsureBlockAsync(
            airport, ContentBlockType.Table, 20,
            titleEn: "Transport to city center", titleAr: "المواصلات إلى وسط المدينة", titleKu: "گواستنەوە بۆ ناوەندی شار",
            jsonEn: "{ \"seedKey\":\"gz_airport_transport_table\", \"headers\":[\"Transport\",\"Time\",\"Cost\",\"Notes\"], \"rows\":[[\"Metro\",\"45 min\",\"~7 CNY\",\"Cheapest\"],[\"Taxi\",\"30-50 min\",\"~120 CNY\",\"Comfort\"],[\"DiDi\",\"30-50 min\",\"~100 CNY\",\"App booking\"]] }",
            jsonAr: "{ \"seedKey\":\"gz_airport_transport_table\", \"headers\":[\"الوسيلة\",\"الوقت\",\"التكلفة\",\"ملاحظات\"], \"rows\":[[\"المترو\",\"45 دقيقة\",\"~7 يوان\",\"الأرخص\"],[\"تاكسي\",\"30-50 دقيقة\",\"~120 يوان\",\"مريح\"],[\"ديدي\",\"30-50 دقيقة\",\"~100 يوان\",\"حجز عبر التطبيق\"]] }",
            jsonKu: "{ \"seedKey\":\"gz_airport_transport_table\", \"headers\":[\"جۆری گواستنەوە\",\"کات\",\"نرخ\",\"تێبینی\"], \"rows\":[[\"مەترۆ\",\"45 خولەک\",\"~7 یوان\",\"هەرزانترین\"],[\"تەکسی\",\"30-50 خولەک\",\"~120 یوان\",\"ئاسایش\"],[\"DiDi\",\"30-50 خولەک\",\"~100 یوان\",\"لە ڕێگەی ئەپ\"]] }"
        );

        // =========================
        // Blocks: TRANSPORTATION
        // =========================
        await EnsureBlockAsync(
            transport, ContentBlockType.Checklist, 10,
            titleEn: "Recommended apps", titleAr: "تطبيقات مهمة", titleKu: "ئەپە پێویستەکان",
            jsonEn: "{ \"seedKey\":\"gz_transport_apps\", \"items\":[\"Metro app / Maps\",\"DiDi\",\"WeChat\",\"Alipay\"] }",
            jsonAr: "{ \"seedKey\":\"gz_transport_apps\", \"items\":[\"تطبيق المترو/الخرائط\",\"ديدي\",\"WeChat\",\"Alipay\"] }",
            jsonKu: "{ \"seedKey\":\"gz_transport_apps\", \"items\":[\"نەخشە/ئەپی مەترۆ\",\"DiDi\",\"WeChat\",\"Alipay\"] }"
        );

        // =========================
        // Blocks: MARKETS + HOTELS + SHIPPING (simple starters)
        // =========================
        await EnsureBlockAsync(
            markets, ContentBlockType.Alert, 10,
            titleEn: "Markets tip", titleAr: "نصيحة الأسواق", titleKu: "ئامۆژگاری بازاڕ",
            jsonEn: "{ \"seedKey\":\"gz_markets_tip\", \"style\":\"info\", \"text\":\"Start with markets near your hotel and group visits by product category.\" }",
            jsonAr: "{ \"seedKey\":\"gz_markets_tip\", \"style\":\"info\", \"text\":\"ابدأ بالأسواق القريبة من الفندق ورتب الزيارات حسب فئة المنتج.\" }",
            jsonKu: "{ \"seedKey\":\"gz_markets_tip\", \"style\":\"info\", \"text\":\"لە بازاڕە نزیکەکانی هۆتێل دەستپێبکە و سەردانەکان بە پێی جۆری کاڵا ڕێکبخە.\" }"
        );

        await EnsureBlockAsync(
            hotels, ContentBlockType.Alert, 10,
            titleEn: "Hotel tip", titleAr: "نصيحة الفنادق", titleKu: "ئامۆژگاری هۆتێل",
            jsonEn: "{ \"seedKey\":\"gz_hotels_tip\", \"style\":\"info\", \"text\":\"Choose hotels near metro stations for faster movement.\" }",
            jsonAr: "{ \"seedKey\":\"gz_hotels_tip\", \"style\":\"info\", \"text\":\"اختر فندقًا قريبًا من المترو لتسهيل التنقل.\" }",
            jsonKu: "{ \"seedKey\":\"gz_hotels_tip\", \"style\":\"info\", \"text\":\"هۆتێلێک هەڵبژێرە نزیک بە مەترۆ بۆ گەشتێکی خێراتر.\" }"
        );

        await EnsureBlockAsync(
            shipping, ContentBlockType.Steps, 10,
            titleEn: "Basic shipping flow", titleAr: "خطوات الشحن الأساسية", titleKu: "هەنگاوەکانی بنەڕەتی ناردن",
            jsonEn: "{ \"seedKey\":\"gz_shipping_steps\", \"steps\":[{\"title\":\"Confirm order\",\"text\":\"Confirm item specs, quantity, and packaging.\"},{\"title\":\"Choose shipping method\",\"text\":\"Air (fast), Sea (cheap), Express (door-to-door).\"},{\"title\":\"Prepare documents\",\"text\":\"Invoice, packing list, labels.\"},{\"title\":\"Track shipment\",\"text\":\"Use tracking number and monitor clearance.\"}] }",
            jsonAr: "{ \"seedKey\":\"gz_shipping_steps\", \"steps\":[{\"title\":\"تأكيد الطلب\",\"text\":\"تأكد من المواصفات والكمية والتغليف.\"},{\"title\":\"اختيار طريقة الشحن\",\"text\":\"جوي (سريع)، بحري (أرخص)، سريع (باب لباب).\"},{\"title\":\"تجهيز المستندات\",\"text\":\"فاتورة، قائمة تعبئة، ملصقات.\"},{\"title\":\"تتبع الشحنة\",\"text\":\"استخدم رقم التتبع وراقب التخليص.\"}] }",
            jsonKu: "{ \"seedKey\":\"gz_shipping_steps\", \"steps\":[{\"title\":\"پشتڕاستکردنەوەی داواکاری\",\"text\":\"مواصفات و ژمارە و پەککردنەوە پشتڕاست بکە.\"},{\"title\":\"هەڵبژاردنی شێوازی ناردن\",\"text\":\"هەوایی (خێرا)، دەریایی (هەرزان)، خێرا/Express (دەرگا بۆ دەرگا).\"},{\"title\":\"ئامادەکردنی بەڵگەنامە\",\"text\":\"فاکتۆر، لیستی پەککردنەوە، لیبڵ.\"},{\"title\":\"بەدواداچوونی ناردن\",\"text\":\"بە ژمارەی تڕاکینگ و پاککردنەوەی گومرک چاودێری بکە.\"}] }"
        );

        await tx.CommitAsync();
    }
}
