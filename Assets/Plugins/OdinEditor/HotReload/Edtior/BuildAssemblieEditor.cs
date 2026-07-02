using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEditor;
using UnityEditor.Compilation;
using System.Collections;




public static class BuildAssemblieEditor
    {


        [MenuItem("Tools/BuildLogic _F8")]
        public static void BuildLogic()
        {
            if (!Directory.Exists(Define.StreamingAssetsPath))
            {
                Directory.CreateDirectory(Define.StreamingAssetsPath);
            }
            string[] logicFiles = Directory.GetFiles(Define.StreamingAssetsPath, "HotReLoad_*");
            foreach (string file in logicFiles)
            {
                File.Delete(file);
            }

            Debug.Log("开始编译");
            int random = RandomHelper.RandomNumber(100000000, 999999999);
            string logicFile = "HotReLoad_"+random;
            //  u3d 2017
             var refDLL= new string[] { Define.Assembly_CSharp_Dll_Path };
            //u3d 2019
            //var refDLL = new string[] { Define.HotReLoadRunTime_Dll_Path };
            BuildAssemblieEditor.BuildMuteAssembly(logicFile, new[]
            {
                "CSharpHotReLoad/VS类库工程/Codes/"
            }, refDLL);
        
          //  var d= System.Assembly.GetExecutingAssembly().Location
            //UNITYRef.dll
            //new[]{Path.Combine(Define.BuildOutputDir, "Data.dll")
    }

        private static void BuildMuteAssembly(string assemblyName, string[] CodeDirectorys, string[] additionalReferences)
        {
            List<string> scripts = new List<string>();
            for (int i = 0; i < CodeDirectorys.Length; i++)
            {
                DirectoryInfo dti = new DirectoryInfo(CodeDirectorys[i]);
                FileInfo[] fileInfos = dti.GetFiles("*.cs", System.IO.SearchOption.AllDirectories);
                for (int j = 0; j < fileInfos.Length; j++)
                {
                    scripts.Add(fileInfos[j].FullName);
                }
            }

            string dllPath = Path.Combine(Define.StreamingAssetsPath, assemblyName+".dll");
            string pdbPath = Path.Combine(Define.StreamingAssetsPath, assemblyName+".pdb");
            File.Delete(dllPath);
            File.Delete(pdbPath);

           // Directory.CreateDirectory(Define.StreamingAssetsPath);

            AssemblyBuilder assemblyBuilder = new AssemblyBuilder(dllPath, scripts.ToArray());

            //启用UnSafe
            assemblyBuilder.compilerOptions.AllowUnsafeCode = true;

            BuildTargetGroup buildTargetGroup = BuildPipeline.GetBuildTargetGroup(EditorUserBuildSettings.activeBuildTarget);
            
           // assemblyBuilder.compilerOptions.CodeOptimization = codeOptimization;
            assemblyBuilder.compilerOptions.ApiCompatibilityLevel = PlayerSettings.GetApiCompatibilityLevel(buildTargetGroup);
        // assemblyBuilder.compilerOptions.ApiCompatibilityLevel = ApiCompatibilityLevel.;
        //引用UNITY 的类库
             assemblyBuilder.referencesOptions = ReferencesOptions.UseEngineModules;
              assemblyBuilder.additionalReferences = additionalReferences;

            assemblyBuilder.flags = AssemblyBuilderFlags.None;
            //AssemblyBuilderFlags.None                 正常发布
            //AssemblyBuilderFlags.DevelopmentBuild     开发模式打包
            //AssemblyBuilderFlags.EditorAssembly       编辑器状态
            //assemblyBuilder.referencesOptions = ReferencesOptions.UseEngineModules;
            

            assemblyBuilder.buildTarget = EditorUserBuildSettings.activeBuildTarget;

            assemblyBuilder.buildTargetGroup = buildTargetGroup;

            assemblyBuilder.buildStarted += delegate (string assemblyPath) { Debug.LogFormat("build start：" + assemblyPath); };

            assemblyBuilder.buildFinished += delegate (string assemblyPath, CompilerMessage[] compilerMessages)
            {
                int errorCount = compilerMessages.Count(m => m.type == CompilerMessageType.Error);
                int warningCount = compilerMessages.Count(m => m.type == CompilerMessageType.Warning);

                Debug.LogFormat("Warnings: {0} - Errors: {1}", warningCount, errorCount);

                if (warningCount > 0)
                {
                    Debug.LogFormat("有{0}个Warning!!!", warningCount);
                }

                if (errorCount > 0)
                {
                    for (int i = 0; i < compilerMessages.Length; i++)
                    {
                        if (compilerMessages[i].type == CompilerMessageType.Error)
                        {
                            Debug.LogError(compilerMessages[i].message);
                        }
                    }
                }
            };

            //开始构建
            if (!assemblyBuilder.Build())
            {
                Debug.LogErrorFormat("build fail：" + assemblyBuilder.assemblyPath);
                return;
            }

            //  Assembly.load
        }

        private static void AfterCompiling()
        {
            var CodeDir = Application.streamingAssetsPath;
            while (EditorApplication.isCompiling)
            {
                Debug.Log("Compiling wait1");
                // 主线程sleep并不影响编译线程
                Thread.Sleep(1000);
                Debug.Log("Compiling wait2");
            }

            Debug.Log("Compiling finish");

            Directory.CreateDirectory(CodeDir);
            File.Copy(Path.Combine(Define.StreamingAssetsPath, "Code.dll"), Path.Combine(CodeDir, "Code.dll.bytes"), true);
            File.Copy(Path.Combine(Define.StreamingAssetsPath, "Code.pdb"), Path.Combine(CodeDir, "Code.pdb.bytes"), true);
            AssetDatabase.Refresh();
            Debug.Log("copy Code.dll to Bundles/Code success!");

     

            Debug.Log("build success!");
        }

        [MenuItem("Tools/ShowTypes _F7")]
        public static void LoadLogic()
        {
          

            // 傻屌Unity在这里搞了个傻逼优化，认为同一个路径的dll，返回的程序集就一样。所以这里每次编译都要随机名字
            string[] logicFiles = Directory.GetFiles(Define.StreamingAssetsPath, "HotReLoad*.dll");
            if (logicFiles.Length != 1)
            {
                throw new Exception("Logic dll count != 1");
            }

            string logicName = Path.GetFileNameWithoutExtension(logicFiles[0]);
            byte[] assBytes = File.ReadAllBytes(Path.Combine(Define.StreamingAssetsPath, logicName+".dll"));
            // byte[] pdbBytes = File.ReadAllBytes(Path.Combine(Define.BuildOutputDir, $"{logicName}.pdb"));
            byte[] pdbBytes = File.ReadAllBytes(Path.Combine(Define.StreamingAssetsPath, logicName + ".dll.mdb"));

            System.Reflection.Assembly hotfixAssembly = System.Reflection.Assembly.Load(assBytes, pdbBytes);

            // List<Type> listType = new List<Type>();
            // listType.AddRange(this.assembly.GetTypes());
            // listType.AddRange(hotfixAssembly.GetTypes());
            // this.allTypes = listType.ToArray();

            // Debug.Log(this.allTypes.Length);

            Debug.Log(hotfixAssembly.GetTypes().Length);
           
        }
    }

