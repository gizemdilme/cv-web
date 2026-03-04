using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using CvWeb.Data;
using CvWeb.Models;

namespace CvWeb.Services
{
    public interface IPdfService
    {
        byte[] GenerateCvPdf(int? aboutId = null);
    }

    public class PdfService : IPdfService
    {
        private readonly CvDbContext _context;

        public PdfService(CvDbContext context)
        {
            _context = context;
            // Configure QuestPDF license
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GenerateCvPdf(int? aboutId = null)
        {
            // Get data from database
            var about = aboutId.HasValue 
                ? _context.Abouts.Find(aboutId.Value) 
                : _context.Abouts.FirstOrDefault();
            
            var skills = _context.Skills.ToList();
            var education = _context.Educations.ToList();
            var experience = _context.Experiences.ToList();
            var awards = _context.Awards.ToList();
            var interests = _context.Interests.FirstOrDefault();

            // Generate PDF
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                    page.Header().Element(c => ComposeHeader(c, about));
                    page.Content().Element(c => ComposeContent(c, about, skills, education, experience, awards, interests));
                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        private void ComposeHeader(IContainer container, About? about)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    if (about != null)
                    {
                        column.Item().Text($"{about.Ad} {about.Soyad}")
                            .FontSize(24)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                        
                        if (!string.IsNullOrEmpty(about.Aciklama))
                        {
                            column.Item().Text(about.Aciklama)
                                .FontSize(11)
                                .FontColor(Colors.Grey.Darken1)
                                .LineHeight(1.4f);
                        }
                    }
                    else
                    {
                        column.Item().Text("Özgeçmiş")
                            .FontSize(24)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                    }
                });

                row.ConstantItem(120).Column(column =>
                {
                    if (!string.IsNullOrEmpty(about?.Mail))
                    {
                        column.Item().Text($"{about.Mail}")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken1);
                    }
                    if (!string.IsNullOrEmpty(about?.Telefon))
                    {
                        column.Item().Text($"{about.Telefon}")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken1);
                    }
                    if (!string.IsNullOrEmpty(about?.Adres))
                    {
                        column.Item().Text($"{about.Adres}")
                            .FontSize(9)
                            .FontColor(Colors.Grey.Darken1);
                    }
                });
            });

            container.PaddingBottom(15);
        }

        private void ComposeContent(IContainer container, About? about, List<Skills> skills, 
            List<Education> education, List<Experience> experience, List<Awards> awards, Interests? interests)
        {
            container.Column(column =>
            {
                // Summary / About
                if (!string.IsNullOrEmpty(about?.Aciklama))
                {
                    column.Item().PaddingTop(10).Column(c =>
                    {
                        c.Item().Text("HAKKIMDA")
                            .FontSize(12)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(8).Text(about.Aciklama).LineHeight(1.5f);
                    });
                }

                // Education
                if (education.Any())
                {
                    column.Item().PaddingTop(15).Column(c =>
                    {
                        c.Item().Text("EĞİTİM")
                            .FontSize(12)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(8);
                        
                        foreach (var edu in education)
                        {
                            c.Item().Row(row =>
                            {
                                row.RelativeItem().Column(col =>
                                {
                                    col.Item().Text(edu.Baslik).Bold().FontSize(11);
                                    if (!string.IsNullOrEmpty(edu.Altbaslik1))
                                        col.Item().Text(edu.Altbaslik1).FontSize(10).FontColor(Colors.Grey.Darken1);
                                    if (!string.IsNullOrEmpty(edu.Altbaslik2))
                                        col.Item().Text(edu.Altbaslik2).FontSize(10).FontColor(Colors.Grey.Darken1);
                                });
                                if (!string.IsNullOrEmpty(edu.Tarih))
                                {
                                    row.ConstantItem(80).AlignRight().Text(edu.Tarih)
                                        .FontSize(9)
                                        .FontColor(Colors.Grey.Darken1);
                                }
                            });
                            c.Item().PaddingBottom(8);
                        }
                    });
                }

                // Experience
                if (experience.Any())
                {
                    column.Item().PaddingTop(15).Column(c =>
                    {
                        c.Item().Text("İŞ DENEYİMİ")
                            .FontSize(12)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(8);
                        
                        foreach (var exp in experience)
                        {
                            c.Item().Row(row =>
                            {
                                row.RelativeItem().Column(col =>
                                {
                                    col.Item().Text(exp.Baslik).Bold().FontSize(11);
                                    if (!string.IsNullOrEmpty(exp.Altbaslik))
                                        col.Item().Text(exp.Altbaslik).FontSize(10).FontColor(Colors.Grey.Darken1);
                                    if (!string.IsNullOrEmpty(exp.Aciklama))
                                        col.Item().Text(exp.Aciklama).FontSize(10).LineHeight(1.4f);
                                });
                                if (!string.IsNullOrEmpty(exp.Tarih))
                                {
                                    row.ConstantItem(80).AlignRight().Text(exp.Tarih)
                                        .FontSize(9)
                                        .FontColor(Colors.Grey.Darken1);
                                }
                            });
                            c.Item().PaddingBottom(8);
                        }
                    });
                }

                // Skills
                if (skills.Any())
                {
                    column.Item().PaddingTop(15).Column(c =>
                    {
                        c.Item().Text("BİLGİSAYAR BİLİMLERİ / YETENEKLER")
                            .FontSize(12)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                        
                        var skillTexts = skills.Select(s => s.Yetenek).ToList();
                        var skillString = string.Join(" | ", skillTexts);
                        c.Item().PaddingTop(8).Text(skillString).FontSize(10).LineHeight(1.5f);
                    });
                }

                // Interests
                if (interests != null && (!string.IsNullOrEmpty(interests.Aciklama1) || !string.IsNullOrEmpty(interests.Acikalama2)))
                {
                    column.Item().PaddingTop(15).Column(c =>
                    {
                        c.Item().Text("İLGİ ALANLARI")
                            .FontSize(12)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                        
                        var interestParts = new List<string>();
                        if (!string.IsNullOrEmpty(interests.Aciklama1))
                            interestParts.Add(interests.Aciklama1);
                        if (!string.IsNullOrEmpty(interests.Acikalama2))
                            interestParts.Add(interests.Acikalama2);
                        
                        c.Item().PaddingTop(8).Text(string.Join(" | ", interestParts)).FontSize(10).LineHeight(1.5f);
                    });
                }

                // Awards
                if (awards.Any())
                {
                    column.Item().PaddingTop(15).Column(c =>
                    {
                        c.Item().Text("ÖDÜLLER")
                            .FontSize(12)
                            .Bold()
                            .FontColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                        c.Item().PaddingTop(8);
                        
                        foreach (var award in awards)
                        {
                            c.Item().Text($"• {award.Acikalama}").FontSize(10);
                            c.Item().PaddingBottom(4);
                        }
                    });
                }
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.AlignCenter().Text(text =>
            {
                text.Span("Sayfa ").FontSize(8).FontColor(Colors.Grey.Medium);
                text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                text.Span(" / ").FontSize(8).FontColor(Colors.Grey.Medium);
                text.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
            });
        }
    }
}

