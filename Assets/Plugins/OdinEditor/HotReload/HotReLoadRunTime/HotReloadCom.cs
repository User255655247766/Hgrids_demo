using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;



public class HotReloadCom : MonoBehaviour
{
	public string className;
	Type type;
	private Component Cominstance;

	void Awake()
	{
		type = HotReloadMgr.Instance.GetDllTypeDll(className);
      
        Cominstance = this.gameObject.AddComponent(type);

	}
	public void HotReLoadFunc()
	{
		HotReloadMgr.Instance.LoadLogic();
        //刷新
        var hotReloadfunc = HotReloadMgr.Instance.GetMethod(className, "HelloWolrdFunc");
        var field=type.GetField("HotReloadFunc");

        field.SetValue(Cominstance, hotReloadfunc);
    }


}

