using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class BlogController : Controller
    {
        private readonly AIContext _context;

        public BlogController(AIContext context)
        {
            _context = context;
        }

        public IActionResult BlogList()
        {
            return View();
        }

        public IActionResult GetBlogByKategori(int id)
        {
            ViewBag.c = id;
            return View();
        }


        public IActionResult BlogDetail(int id)
        {
            ViewBag.i = id == 0 ? 1 : id;
            return View();
        }


        public PartialViewResult GetBlog()
        {
            return PartialView();
        }


        [HttpPost]
        public IActionResult GetBlog(string keyword)
        {
            return View();
        }


        [HttpGet]
        public PartialViewResult AddComment()
        {
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> AddComment(Comment comment)
        {
            comment.CommentDate = DateTime.Now;
            comment.AppUserId = "";

            using (var client = new HttpClient())
            {
                var apiKey = "";
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue
                    ("Bearer", apiKey);
                try
                {
                    var translateRequestBody = new
                    {
                        inputs = comment.CommentDetail
                    };
                    var translateJson = JsonSerializer.Serialize(translateRequestBody);
                    var translateContent = new StringContent(translateJson, Encoding.UTF8, "application/json");
                    var translateResponse = await client.PostAsync("https://api-inference.huggingface.co/models/Helsinki-NLP/opus-mt-tr-en", translateContent);
                    var translateResponseString = await translateResponse.Content.ReadAsStringAsync();
                    string enText = comment.CommentDetail;
                    if (translateResponseString.TrimStart().StartsWith("["))
                    {
                        var transalateDoc = JsonDocument.Parse(translateResponseString);
                        enText = transalateDoc.RootElement[0].GetProperty("translation_text").GetString();
                    }
                    //ViewBag.v = enText;

                    var toksikRequestBody = new
                    {
                        inputs = enText
                    };

                    var toksikJson = JsonSerializer.Serialize(toksikRequestBody);
                    var toksikContent = new StringContent(toksikJson, Encoding.UTF8, "application/json");
                    var toksikResponse = await client.PostAsync("https://api-inference.huggingface.co/models/unitary/toxic-bert", toksikContent);
                    var toksikResponseString = await toksikResponse.Content.ReadAsStringAsync();

                    if (toksikResponseString.TrimStart().StartsWith("["))
                    {
                        var toksikDoc = JsonDocument.Parse(toksikResponseString);
                        foreach (var item in toksikDoc.RootElement[0].EnumerateArray())
                        {
                            string label = item.GetProperty("label").GetString();
                            double score = item.GetProperty("score").GetDouble();

                            if (score > 0.5)
                            {
                                comment.CommentStatus = "Toksik Yorum!!!";
                                break;
                            }
                        }
                    }
                    if (string.IsNullOrEmpty(comment.CommentStatus))
                    {
                        comment.CommentStatus = "Yorum Onaylandı";
                    }
                }

                catch (Exception ex)
                {
                    comment.CommentStatus = "onay bekliyor";
                }
            }


            _context.Comments.Add(comment);
            _context.SaveChanges();
            return RedirectToAction("BlogList");
        }

    }
}
