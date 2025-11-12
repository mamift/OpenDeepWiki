using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using KoalaWiki.Domains;
using KoalaWiki.Domains.DocumentFile;
using KoalaWiki.Domains.Warehouse;

namespace KoalaWiki.Infrastructure;

public class DocumentsHelper
{
    /// <summary>
    /// 处理目录项，递归生成文档目录
    /// </summary>
    /// <param name="items"></param>
    /// <param name="parentId">上级id</param>
    /// <param name="parentTitle">上级标题</param>
    /// <param name="warehouse"></param>
    /// <param name="document"></param>
    /// <param name="documents"></param>
    public static void ProcessCatalogueItems(List<DocumentResultCatalogueItem> items, string? parentId,
        string? parentTitle,
        Warehouse warehouse,
        Document document, List<DocumentCatalog> documents)
    {
        var order = 0; // 创建排序计数器
        foreach (var item in items)
        {
            item.title = item.title.Replace(" ", "");

            var url = string.IsNullOrEmpty(parentTitle) ? item.title : $"{parentTitle}_{item.title}";
            var documentItem = new DocumentCatalog
            {
                WarehouseId = warehouse.Id,
                Description = item.title,
                Id = Guid.NewGuid() + item.title,
                Name = item.name,
                Url = url,
                DucumentId = document.Id,
                ParentId = parentId,
                Prompt = item.prompt,
                Order = order++ // 为当前层级的每个项目设置顺序值并递增
            };

            documents.Add(documentItem);

            if (item.children != null)
                ProcessCatalogueItems(item.children.ToList(), documentItem.Id, documentItem.Url, warehouse, document,
                    documents);
        }
    }

    /// <summary>
    /// 读取仓库的ReadMe文件
    /// </summary>
    /// <returns></returns>
    public static async Task<string> ReadMeFile(string path)
    {
        var readmePath = Path.Combine(path, "README.md");
        if (File.Exists(readmePath))
        {
            return await File.ReadAllTextAsync(readmePath);
        }

        readmePath = Path.Combine(path, "README.rst");
        if (File.Exists(readmePath))
        {
            return await File.ReadAllTextAsync(readmePath);
        }

        readmePath = Path.Combine(path, "README.txt");
        if (File.Exists(readmePath))
        {
            return await File.ReadAllTextAsync(readmePath);
        }

        readmePath = Path.Combine(path, "README");
        if (File.Exists(readmePath))
        {
            return await File.ReadAllTextAsync(readmePath);
        }

        return string.Empty;
    }

    /// <summary>
    /// 获取模型的最大tokens数量
    /// </summary>
    /// <param name="model"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int? GetMaxTokens(string model)
    {
        // 兼容火山
        if (model.Equals("kimi-k2-250711", StringComparison.CurrentCultureIgnoreCase))
        {
            return 32768;
        }

        if (model.StartsWith("kimi-k2", StringComparison.CurrentCultureIgnoreCase))
        {
            return 128000;
        }

        if (model.StartsWith("deepseek-r1", StringComparison.CurrentCultureIgnoreCase))
        {
            return 32768;
        }

        //if (model.StartsWith("o"))
        //{
        //    return 65535;
        //}

        if (model.StartsWith("MiniMax-M1", StringComparison.CurrentCultureIgnoreCase))
        {
            return 40000;
        }

        if (model.StartsWith("qwen/qwen3-next-80b-a3b-instruct", StringComparison.CurrentCultureIgnoreCase))
        {
            return 32768;
        }

        switch (model)
        {
            case string s1 when s1.Contains("deepseek-chat", StringComparison.CurrentCultureIgnoreCase):
                return 8192;
            case string s2 when s2.Contains("DeepSeek-V3", StringComparison.CurrentCultureIgnoreCase):
                return 16384;
            case string s3 when s3.Contains("QwQ-32B", StringComparison.CurrentCultureIgnoreCase):
                return 8192;
            case string s4 when s4.Contains("gpt-4.1-mini", StringComparison.CurrentCultureIgnoreCase):
            case string s5 when s5.Contains("gpt-4.1", StringComparison.CurrentCultureIgnoreCase):
                return 32768;
            case string s6 when s6.Contains("gpt-4o", StringComparison.CurrentCultureIgnoreCase):
                return 16384;
            case string s7 when s7.Contains("o4-mini", StringComparison.CurrentCultureIgnoreCase):
                return 32768;
            case string s8 when s8.Contains("doubao-1-5-pro-256k-250115", StringComparison.CurrentCultureIgnoreCase):
                return 256000;
            case string s9 when s9.Contains("o3-mini", StringComparison.CurrentCultureIgnoreCase):
                return 32768;
            case string s10 when s10.Contains("Qwen/Qwen3-235B-A22B", StringComparison.CurrentCultureIgnoreCase):
                return null;
            case string s11 when s11.Contains("grok-3", StringComparison.CurrentCultureIgnoreCase):
                return 65536;
            case string s12 when s12.Contains("qwen2.5-coder-3b-instruct", StringComparison.CurrentCultureIgnoreCase):
                return 65535;
            case string s13 when s13.Contains("qwen3-235b-a22b", StringComparison.CurrentCultureIgnoreCase):
                return 16384;
            case string s14 when s14.Contains("claude-sonnet-4-20250514", StringComparison.CurrentCultureIgnoreCase):
                return 63999;
            case string s15 when s15.Contains("gemini-2.5-pro", StringComparison.CurrentCultureIgnoreCase):
            case string s16 when s16.Contains("gemini-2.5-flash", StringComparison.CurrentCultureIgnoreCase):
            case string s17 when s17.Contains("Qwen3-32B", StringComparison.CurrentCultureIgnoreCase):
            case string s18 when s18.Contains("glm-4.5", StringComparison.CurrentCultureIgnoreCase):
            case string s19 when s19.Contains("zai-org/glm-4.5", StringComparison.CurrentCultureIgnoreCase):
            case string s20 when s20.Contains("glm-4.5v", StringComparison.CurrentCultureIgnoreCase):
            case string s21 when s21.Contains("deepseek-r1:32b-qwen-distill-fp16", StringComparison.CurrentCultureIgnoreCase):
                return 32768;
            default:
                if (model.StartsWith("openai", StringComparison.CurrentCultureIgnoreCase))
                {
                    return 16384;
                }
                return 8000;
        }
    }

    /// <summary>
    /// 解析指定目录下单.gitignore配置忽略的文件
    /// </summary>
    /// <returns></returns>
    public static string[] GetIgnoreFiles(string path)
    {
        var ignoreFiles = new List<string>();
        
        var ignoreFilePath = Path.Combine(path, ".gitignore");
        if (File.Exists(ignoreFilePath))
        {
            // 需要去掉注释
            var lines = File.ReadAllLines(ignoreFilePath);
            ignoreFiles.AddRange(lines.Where(x => !string.IsNullOrWhiteSpace(x) && !x.StartsWith("#"))
                .Select(x => x.Trim()));
        }

        // 始终添加配置的排除文件和文件夹
        ignoreFiles.AddRange(DocumentOptions.ExcludedFiles);
        ignoreFiles.AddRange(DocumentOptions.ExcludedFolders);

        return ignoreFiles.ToArray();
    }

    public static List<PathInfo> GetCatalogueFiles(string path)
    {
        var ignoreFiles = GetIgnoreFiles(path);

        var pathInfos = new List<PathInfo>();
        // 递归扫描目录所有文件和目录
        ScanDirectory(path, pathInfos, ignoreFiles);
        return pathInfos;
    }

    public static string GetCatalogue(string path)
    {
        var ignoreFiles = GetIgnoreFiles(path);

        var pathInfos = new List<PathInfo>();
        // 递归扫描目录所有文件和目录
        ScanDirectory(path, pathInfos, ignoreFiles);
        var catalogue = new StringBuilder();

        foreach (var info in pathInfos)
        {
            // 删除前缀 Constant.GitPath
            var relativePath = info.Path.Replace(path, "").TrimStart('\\');

            // 过滤.开头的文件
            if (relativePath.StartsWith("."))
                continue;

            catalogue.Append($"{relativePath}\n");
        }

        // 直接返回
        return catalogue.ToString();
    }

    /// <summary>
    /// 获取优化的树形目录结构，大幅节省tokens
    /// </summary>
    /// <param name="path">扫描路径</param>
    /// <param name="format">输出格式：compact(紧凑文本)、json(JSON格式)、pathlist(优化路径列表)、unix(Unix风格树形结构)</param>
    /// <returns>优化后的目录结构</returns>
    public static string GetCatalogueOptimized(string path, string format = "compact")
    {
        var ignoreFiles = GetIgnoreFiles(path);
        var pathInfos = new List<PathInfo>();

        // 递归扫描目录所有文件和目录
        ScanDirectory(path, pathInfos, ignoreFiles);

        // 构建文件树
        var fileTree = FileTreeBuilder.BuildTree(pathInfos, path);

        return format.ToLower() switch
        {
            "json" => FileTreeBuilder.ToCompactJson(fileTree),
            "pathlist" => string.Join("\n", FileTreeBuilder.ToPathList(fileTree)),
            "unix" => FileTreeBuilder.ToUnixTree(fileTree),
            "compact" or _ => FileTreeBuilder.ToCompactString(fileTree)
        };
    }


    public static void ScanDirectory(string directoryPath, List<PathInfo> infoList, string[] ignoreFiles)
    {
        // 使用栈来避免递归调用栈溢出
        var directoriesToProcess = new Stack<string>();
        directoriesToProcess.Push(directoryPath);

        while (directoriesToProcess.Count > 0)
        {
            var currentDirectory = directoriesToProcess.Pop();

            try
            {
                // 遍历当前目录的所有文件
                var files = Directory.GetFiles(currentDirectory);
                infoList.AddRange(from file in files.Where(file =>
                    {
                        var filename = Path.GetFileName(file);

                        // 支持*的匹配
                        foreach (var pattern in ignoreFiles)
                        {
                            if (string.IsNullOrWhiteSpace(pattern) || pattern.StartsWith("#"))
                                continue;

                            var trimmedPattern = pattern.Trim();

                            // 转换gitignore模式到正则表达式
                            if (trimmedPattern.Contains('*'))
                            {
                                string regexPattern = "^" + Regex.Escape(trimmedPattern).Replace("\\*", ".*") + "$";
                                if (Regex.IsMatch(filename, regexPattern, RegexOptions.IgnoreCase))
                                    return false;
                            }
                            else if (filename.Equals(trimmedPattern, StringComparison.OrdinalIgnoreCase))
                            {
                                return false;
                            }
                        }

                        return true;
                    })
                    let fileInfo = new FileInfo(file)
                    // TODO 过滤掉大于 800kb 
                    where fileInfo.Length <= 800 * 1024 // 800KB
                    select new PathInfo { Path = file, Name = fileInfo.Name, Type = "File" });

                // 遍历当前目录的所有子目录
                var directories = Directory.GetDirectories(currentDirectory);
                foreach (var directory in directories)
                {
                    var dirName = Path.GetFileName(directory);

                    // 过滤.开头目录
                    if (dirName.StartsWith("."))
                        continue;

                    // 支持通配符匹配目录
                    bool shouldIgnore = false;
                    foreach (var pattern in ignoreFiles)
                    {
                        if (string.IsNullOrWhiteSpace(pattern) || pattern.StartsWith("#"))
                            continue;

                        var trimmedPattern = pattern.Trim();

                        // 如果模式以/结尾，表示只匹配目录
                        bool directoryPattern = trimmedPattern.EndsWith("/");
                        if (directoryPattern)
                            trimmedPattern = trimmedPattern.TrimEnd('/');

                        // 转换gitignore模式到正则表达式
                        if (trimmedPattern.Contains('*'))
                        {
                            string regexPattern = "^" + Regex.Escape(trimmedPattern).Replace("\\*", ".*") + "$";
                            if (Regex.IsMatch(dirName, regexPattern, RegexOptions.IgnoreCase))
                            {
                                shouldIgnore = true;
                                break;
                            }
                        }
                        else if (dirName.Equals(trimmedPattern, StringComparison.OrdinalIgnoreCase))
                        {
                            shouldIgnore = true;
                            break;
                        }
                    }

                    if (!shouldIgnore)
                    {
                        // 将子目录推入栈中等待处理，而不是递归调用
                        directoriesToProcess.Push(directory);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // 跳过无权限访问的目录
                continue;
            }
            catch (DirectoryNotFoundException)
            {
                // 跳过不存在的目录
                continue;
            }
            catch (IOException)
            {
                // 跳过其他IO异常的目录
                continue;
            }
        }
    }
}