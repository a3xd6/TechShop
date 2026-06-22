using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TechShop.Models;

namespace TechShop.Data
{
    public static class DbSeeder
    {
        public const string AdminRole = "Admin";
        public const string UserRole = "User";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await ctx.Database.MigrateAsync();

            // 1) Roles
            foreach (var role in new[] { AdminRole, UserRole })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2) Default Admin
            const string adminEmail = "admin@techshop.com";
            const string adminPassword = "Admin@123";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Administrator",
                    Address = "TechShop HQ",
                    PhoneNumber = "0000000000"
                };
                var result = await userManager.CreateAsync(admin, adminPassword);
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, AdminRole);
            }

            // 3) Categories (with translations)
            if (!await ctx.Categories.AnyAsync())
            {
                ctx.Categories.AddRange(
                    new Category
                    {
                        Name = "Laptops",
                        Description = "Portable computers for work and gaming",
                        Name_ar = "أجهزة اللابتوب",
                        Name_es = "Portátiles",
                        Name_zh = "笔记本电脑"
                    },
                    new Category
                    {
                        Name = "Smartphones",
                        Description = "Latest mobile phones",
                        Name_ar = "الهواتف الذكية",
                        Name_es = "Smartphones",
                        Name_zh = "智能手机"
                    },
                    new Category
                    {
                        Name = "Accessories",
                        Description = "Headphones, chargers, cables and more",
                        Name_ar = "الإكسسوارات",
                        Name_es = "Accesorios",
                        Name_zh = "配件"
                    },
                    new Category
                    {
                        Name = "Tablets",
                        Description = "Touchscreen tablets and iPads",
                        Name_ar = "الأجهزة اللوحية",
                        Name_es = "Tabletas",
                        Name_zh = "平板电脑"
                    },
                    new Category
                    {
                        Name = "Smart Watches",
                        Description = "Wearable smart devices",
                        Name_ar = "الساعات الذكية",
                        Name_es = "Relojes Inteligentes",
                        Name_zh = "智能手表"
                    }
                );
                await ctx.SaveChangesAsync();
            }

            // 4) Products (with translated descriptions)
            if (!await ctx.Products.AnyAsync())
            {
                var laptops = await ctx.Categories.FirstAsync(c => c.Name == "Laptops");
                var phones  = await ctx.Categories.FirstAsync(c => c.Name == "Smartphones");
                var acc     = await ctx.Categories.FirstAsync(c => c.Name == "Accessories");
                var tablets = await ctx.Categories.FirstAsync(c => c.Name == "Tablets");
                var watches = await ctx.Categories.FirstAsync(c => c.Name == "Smart Watches");

                ctx.Products.AddRange(
                    new Product
                    {
                        Name = "MacBook Pro 16\" M4",
                        Description = "Apple's flagship laptop with M4 chip, 16GB RAM, 512GB SSD. Perfect for professionals.",
                        Description_ar = "جهاز MacBook Pro الرائد من Apple بشريحة M4، ذاكرة 16 جيجابايت، تخزين 512 جيجابايت. مثالي للمحترفين.",
                        Description_es = "La laptop insignia de Apple con chip M4, 16GB RAM, 512GB SSD. Perfecta para profesionales.",
                        Description_zh = "苹果旗舰笔记本，搭载M4芯片，16GB内存，512GB固态硬盘。专业人士的理想选择。",
                        Price = 2499.99m, StockQuantity = 15, CategoryId = laptops.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "Dell XPS 15",
                        Description = "Premium Windows laptop with Intel Core i9, 32GB RAM, 1TB SSD, OLED display.",
                        Description_ar = "لابتوب Windows المتميز مع معالج Core i9، ذاكرة 32 جيجابايت، تخزين 1 تيرابايت، شاشة OLED.",
                        Description_es = "Laptop Windows premium con Intel Core i9, 32GB RAM, 1TB SSD, pantalla OLED.",
                        Description_zh = "高端Windows笔记本，搭载Intel Core i9处理器，32GB内存，1TB固态硬盘，OLED屏幕。",
                        Price = 1899.99m, StockQuantity = 20, CategoryId = laptops.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "iPhone 17 Pro Max",
                        Description = "256GB, Titanium design, A19 Pro chip, ProMotion display.",
                        Description_ar = "سعة 256 جيجابايت، تصميم تيتانيوم، شريحة A19 Pro، شاشة ProMotion.",
                        Description_es = "256GB, diseño de titanio, chip A19 Pro, pantalla ProMotion.",
                        Description_zh = "256GB，钛合金设计，A19 Pro芯片，ProMotion屏幕。",
                        Price = 1299.99m, StockQuantity = 30, CategoryId = phones.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "Samsung Galaxy S26 Ultra",
                        Description = "512GB, S Pen included, 200MP camera, AMOLED display.",
                        Description_ar = "سعة 512 جيجابايت، قلم S Pen مضمّن، كاميرا 200 ميجابيكسل، شاشة AMOLED.",
                        Description_es = "512GB, S Pen incluido, cámara de 200MP, pantalla AMOLED.",
                        Description_zh = "512GB，附带S Pen，2亿像素摄像头，AMOLED屏幕。",
                        Price = 1199.99m, StockQuantity = 25, CategoryId = phones.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "Sony WH-1000XM6 Headphones",
                        Description = "Industry-leading wireless noise cancelling headphones.",
                        Description_ar = "سماعات لاسلكية رائدة في مجال إلغاء الضوضاء.",
                        Description_es = "Auriculares inalámbricos líderes del sector con cancelación de ruido.",
                        Description_zh = "业界领先的无线降噪耳机。",
                        Price = 399.99m, StockQuantity = 50, CategoryId = acc.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "AirPods Pro 3",
                        Description = "Active noise cancellation, spatial audio, USB-C charging.",
                        Description_ar = "إلغاء نشط للضوضاء، صوت مكاني، شحن USB-C.",
                        Description_es = "Cancelación activa de ruido, audio espacial, carga USB-C.",
                        Description_zh = "主动降噪，空间音频，USB-C充电。",
                        Price = 249.99m, StockQuantity = 100, CategoryId = acc.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "iPad Pro 13\" M4",
                        Description = "Liquid Retina XDR display, M4 chip, 256GB. The ultimate iPad experience.",
                        Description_ar = "شاشة Liquid Retina XDR، شريحة M4، سعة 256 جيجابايت. تجربة iPad المثلى.",
                        Description_es = "Pantalla Liquid Retina XDR, chip M4, 256GB. La experiencia iPad definitiva.",
                        Description_zh = "Liquid Retina XDR屏幕，M4芯片，256GB。终极iPad体验。",
                        Price = 1099.99m, StockQuantity = 18, CategoryId = tablets.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "Apple Watch Series 11",
                        Description = "Always-on Retina display, ECG, blood oxygen monitoring, 45mm.",
                        Description_ar = "شاشة Retina دائمة التشغيل، مراقبة تخطيط القلب ونسبة الأكسجين، 45 ملم.",
                        Description_es = "Pantalla Retina siempre activa, ECG, monitor de oxígeno en sangre, 45mm.",
                        Description_zh = "全天候视网膜屏幕，心电图，血氧监测，45毫米。",
                        Price = 429.99m, StockQuantity = 40, CategoryId = watches.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "Samsung Galaxy Watch 8",
                        Description = "Health tracking, GPS, 44mm, Bluetooth + LTE.",
                        Description_ar = "تتبع الصحة، GPS، 44 ملم، Bluetooth + LTE.",
                        Description_es = "Seguimiento de salud, GPS, 44mm, Bluetooth + LTE.",
                        Description_zh = "健康追踪，GPS，44毫米，蓝牙+LTE。",
                        Price = 349.99m, StockQuantity = 35, CategoryId = watches.Id, IsActive = true
                    },
                    new Product
                    {
                        Name = "Logitech MX Master 4",
                        Description = "Advanced wireless mouse for productivity and creators.",
                        Description_ar = "ماوس لاسلكي متطور للإنتاجية والمبدعين.",
                        Description_es = "Ratón inalámbrico avanzado para productividad y creadores.",
                        Description_zh = "面向生产力和创作者的高级无线鼠标。",
                        Price = 99.99m, StockQuantity = 75, CategoryId = acc.Id, IsActive = true
                    }
                );
                await ctx.SaveChangesAsync();
            }
        }
    }
}
