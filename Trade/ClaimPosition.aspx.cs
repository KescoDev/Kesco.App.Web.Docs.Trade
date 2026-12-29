using System;
using System.Collections.Specialized;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class ClaimPosition :  V3.EntityPage
	{
//		protected V3.String ResourceTextLat;
		protected V3.List Unit;

		private int Scale
		{
			get
			{
				int scale=2;
				scale=(pos.CLM._Currency.Length>0&&UE==0)?pos.CLM.Currency.UnitScale:scale;
				return scale;
			}
		}

		public V2.Docs.SCH.Claim.Position pos;

		private int UE
		{
			get { return GetQueryStringIntParameter( "ue" ); }
		}

		protected override void V3_Init()
		{
			base.V3_Init();

			if(!postRequest)
			{
				ChannelRead();
				ChannelClose();
			}

			pos = new V2.Docs.SCH.Claim.Position (entityID.ToString());
			pos.LongLiver=true;

			Un.ReadOnly=MCoef.ReadOnly=true;

			#region Инициализация контролов

			Resource.Binder= new V3.Binder(pos,"_Resource");
			Resource.V3EV_Changed+=new V3.ChangedEventHandler(Resource_V3EV_Changed);
			Resource.DataSource.Root.Add(6);
			Resource.DataSource.Root.Fixed=Resource.DataSource.Root.Enabled=true;
			Resource.NextControl = UnitAdv;

			ResourceText.Binder= new V3.Binder(pos,"_ResourceText");
			ResourceText.V3EV_Changed+=new V3.ChangedEventHandler(ResourceText_V3EV_Changed);

//			ResourceTextLat.Binder= new V3.Binder(pos,"_ResourceTextLat");
//			ResourceTextLat.V3EV_Changed+=new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(ResourceTextLat_V3EV_Changed);

			Un.Binder= new V3.Binder(pos,"_Unit");
			MCoef.Binder= new V3.Binder(pos,"_MCoef");

			UnitAdv.V3EV_BeforeSearch +=new EventHandler(UnitAdv_V3EV_BeforeSearch);
			UnitAdv.V3EV_Changed+=new V3.ChangedEventHandler(UnitAdv_V3EV_Changed);
			UnitAdv.PreRender+=new EventHandler(UnitAdv_PreRender);
			UnitAdv.NextControl =Kolichestvo;

			Kolichestvo.Binder= new V3.Binder(pos,"_Kolichestvo");
			Kolichestvo.PreRender+=new EventHandler(Kolichestvo_PreRender);
			Kolichestvo.V3EV_Changed+=new V3.ChangedEventHandler(Kolichestvo_V3EV_Changed);
			Kolichestvo.NextControl=Unit;

			CostOutNDS.Binder= new V3.Binder(pos,"_CostOutNDS");
			CostOutNDS.PreRender+=new EventHandler(CostOutNDS_PreRender);
			CostOutNDS.V3EV_Changed+=new V3.ChangedEventHandler(CostOutNDS_V3EV_Changed);
			CostOutNDS.NextControl = SummaOutNDS;

			SummaOutNDS.Binder= new V3.Binder(pos,"_SummaOutNDS");
			SummaOutNDS.V3EV_Changed+=new V3.ChangedEventHandler(SummaOutNDS_V3EV_Changed);

			#endregion

			#region Validators

			Resource.Validator = new V3.RequiredValidator();
			ResourceText.Validator = new V3.RequiredValidator();
			Kolichestvo.Validator = new V3.RequiredValidator();
			CostOutNDS.Validator = new V3.RequiredValidator();
			SummaOutNDS.Validator = new V3.RequiredValidator();

			#endregion

			#region Scale

			if(!postRequest)
			{
				if (pos._Resource.Length>0)
					Kolichestvo.MinScale=pos.Resource.GetScale4Unit(pos._Unit,3);
				else
					Kolichestvo.MinScale=3;

				CostOutNDS.MinScale=
					SummaOutNDS.MinScale;

				Resource.SetFocus();
				ResourceText.ReadOnly=true;
//				ResourceText.ReadOnly=ResourceTextLat.ReadOnly=true;
			}

			#endregion

			if( pos._CLM.Length > 0 )
			{
				StringCollection colP = new StringCollection();
				V2.Docs.SCH.Claim clm = pos.CLM;

				if( clm._Zayavitel.Length > 0 && !colP.Contains(clm._Zayavitel) ) colP.Add( clm._Zayavitel );
				if( clm._Narushitel.Length > 0 && !colP.Contains(clm._Narushitel) ) colP.Add( clm._Narushitel );
				if( colP.Count > 0 ) Resource.DataSource.PersonList = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str( colP );
			}
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "Accept": Accept(); break;
				case "Delete": Delete(); break;
				case "DialogRecalc": DialogRecalc(ElCmd.GetAttribute("arg0"),	ElCmd.GetAttribute("arg1"),	ElCmd.GetAttribute("arg2"),
										 (ElCmd.HasAttribute("arg3")?ElCmd.GetAttribute("arg3"):null) //dialogResult
										 );break;
				case "ShowResourceRus" : ShowResourceRus(); break;
//				case "ShowResourceLat" : ShowResourceLat(); break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}
		void ShowResourceRus()
		{
			if (pos._Resource.Length==0||IsPrintVersion) return;
			ResourceText.ReadOnly=!ResourceText.ReadOnly;
			ResourceText.RefreshRequired=true;
			if (!ResourceText.ReadOnly) ResourceText.SetFocus();
		}

		private bool PreSave()
		{
			if (pos._Resource.Length==0)
			{
				V3CS_Alert("Не указазан ресурс.");
				Resource.SetFocus();
				return false;
			}

			if (pos._ResourceText.Length==0)
			{
				V3CS_Alert("Не указазано название ресурса.");
				ResourceText.SetFocus();
				return false;
			}

			if (pos._Kolichestvo.Length==0)
			{
				V3CS_Alert("Не указазано количество.");
				Kolichestvo.SetFocus();
				return false;
			}

			if (pos._Unit.Length==0&&pos._Resource.Length>0)
			{
				if (pos.Resource.ChildOf(V2.Resources.Resource._Producty))
				{
					V3CS_Alert("Для продуктов единица измерения является обязательной.");
					Unit.SetFocus();
					return false;
				}
			}


			if (pos._CostOutNDS.Length==0)
			{
				V3CS_Alert("Не указазана цена без ндс.");
				CostOutNDS.SetFocus();
				return false;
			}
			else if (pos.CostOutNDS<=0)
			{
				V3CS_Alert("Цена без ндс должна быть больше 0.");
				CostOutNDS.SetFocus();
				return false;
			}


			if (pos._SummaOutNDS.Length==0)
			{
				V3CS_Alert("Не указазана сумма без ндс.");
				SummaOutNDS.SetFocus();
				return false;
			}
			else if (pos.SummaOutNDS<=0)
			{
				V3CS_Alert("Сумма без ндс должна быть больше 0.");
				SummaOutNDS.SetFocus();
				return false;
			}

			return true;
		}


		private void Accept()
		{
			if (PreSave())
			{
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pos.CLM._Positions);
				if(!col.Contains(pos._ID)) col.Add(pos._ID);
				pos.CLM._Positions= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

				ChannelWrite();

				JS.Write("window.returnValue='1';window.close();");
			}
		}


		private void Delete()
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(pos.CLM._Positions);

			for(int i=col.Count-1;i>=0;i--)
				if(col[i].Equals(pos._ID))
					col.RemoveAt(i);

			pos.CLM._Positions= Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);

			ChannelWrite();
			JS.Write("window.returnValue='1';window.close();");
		}


		protected void RenderCurrency(System.IO.TextWriter w)
		{
			w.Write((pos.CLM._Currency.Length>0&&UE==0)?pos.CLM.Currency._Name:"у.е.");
		}


		private void Resource_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			pos._Resource = e.NewValue;  //не надо
			ClearUnits();

			if (pos._Resource.Length>0)
			{
				pos._ResourceText = pos.Resource._Name;
//				pos._ResourceTextLat = pos.Resource._NameLat;

				UnitAdv.TryFindSingleValue();
				Kolichestvo.RefreshRequired=true;
			}
			else
			{
				pos._ResourceText="";
//				pos._ResourceText=pos._ResourceTextLat="";
			}
			Un.RefreshRequired=true;
			MCoef.RefreshRequired=true;
		}


		private void Kolichestvo_PreRender(object sender, EventArgs e)
		{
			if (pos._Resource.Length>0)
				Kolichestvo.MinScale=Kolichestvo.MaxScale=pos.Resource.GetScale4Unit(pos._Unit,3);
			else
				Kolichestvo.MinScale=Kolichestvo.MaxScale=3;
		}


		private void UnitAdv_PreRender(object sender, EventArgs e)
		{
			if (pos._Unit.Length==0&&pos._Resource.Length>0&&pos.Resource.ChildOf(V2.Resources.Resource._Producty)) UnitAdv.BackColor=V3.KescoControl.EmergencyColor;
		}


		private void CostOutNDS_PreRender(object sender, EventArgs e)
		{
		}


		private void CostOutNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length>=0)
				pos.Recalc(this, e.OldValue, "2","CostOutNDS", "0", Scale);
		}


		private void SummaOutNDS_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			DialogRecalc(e.OldValue,"4","SummaOutNDS",null);
		}


		private void Kolichestvo_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length>=0) pos.Recalc(this,e.OldValue, "3", "Kolichestvo", "0",Scale);
		}


		private void ResourceText_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
		}

		#region ЕдиницаИзмерения

		void V3CS_RefreshOsnUnit()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderOsnUnit(w);
			JS.Write("document.getElementById('divOsnUnit').innerHTML={0};",AddJSArg(w.ToString()));
		}


		protected void RenderOsnUnit(System.IO.TextWriter w)
		{
			if (pos._MCoef.Length==0) {w.Write(""); return;}
			if (pos._Resource.Length==0) {w.Write(""); return;}
			V2.Resources.Resource res=new V2.Resources.Resource(pos._Resource);
			if (res.Unavailable){w.Write(""); return;}

			if (res._Unit.Length==0||res.Unit.Unavailable) {w.Write(""); return;}

			w.Write(System.Web.HttpUtility.HtmlEncode(res.Unit._SymbolRus));
		}


		void V3CS_RefreshAdvUnit()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderAdvUnit(w);
			JS.Write("document.getElementById('divAdvUnit').innerHTML={0};",AddJSArg(w.ToString()));
		}


		protected void RenderAdvUnit(System.IO.TextWriter w)
		{
			if (pos._Unit.Length==0) {w.Write(""); return;}
			V2.Resources.Unit un = new V2.Resources.Unit(pos._Unit);
			if (un.Unavailable) {w.Write(""); return;}

			w.Write("1 " + System.Web.HttpUtility.HtmlEncode(un._SymbolRus) + " = ");
		}

		#endregion

		private void UnitAdv_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (pos._Resource.Length==0) return;
			UnitAdv.DataSource.Resource.Add(int.Parse(pos._Resource));
			UnitAdv.DataSource.Resource.Enabled= UnitAdv.DataSource.Resource.Fixed= true;
		}


		private void UnitAdv_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			SetUnitInfo(UnitAdv.Value);
			UnitAdv.Value="";
		}


		void ClearUnits()
		{
			UnitAdv.Value="";
			pos._Unit="";
			pos._MCoef="";
			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
		}


		void SetUnitInfo(string _unit)
		{
			if (pos._Resource.Length==0) return;

			V2.Resources.Resource res=new V2.Resources.Resource(pos._Resource);
			if (res.Unavailable) return;

			if (_unit.Equals(V2.Resources.Unit.SysIdOsnUnit)) SetUnitInfoByOsnUnit(res);
			else SetUnitInfoByAdvUnit(res, _unit);
			V3CS_RefreshOsnUnit();
			V3CS_RefreshAdvUnit();
		}


		void SetUnitInfoByOsnUnit(V2.Resources.Resource res)
		{
			ClearUnits();
			pos._Unit= res._Unit; Un.RefreshRequired=true;
			pos._MCoef= "1"; MCoef.RefreshRequired=true;
		}


		void SetUnitInfoByAdvUnit(V2.Resources.Resource res, string _unit)
		{
			ClearUnits();

			V2.Resources.Resource.RcExUnit rxu = new V2.Resources.Resource.RcExUnit(_unit);
			if (rxu.Unavailable) return;

			pos._Unit=  rxu._Unit; Un.RefreshRequired=true;
			pos._MCoef= rxu._Coef; MCoef.RefreshRequired=true;
		}


		#region Recalc
		void DialogRecalc(string oldValue, string inx,string name,string dialogResult)
		{
			if(dialogResult==null)
			{
				JS.Write("doSrvCmd('DialogRecalc','{0}','{1}','{2}',Kesco.windowShowModalDialog('DialogRecalc.aspx',null,{3}));", oldValue,inx,name,
					AddJSArg(new V3.DialogWindowFeatures(420,190,false,false).ToString()));
				return;
			}

			if(dialogResult!=null) pos.Recalc(this,oldValue, inx,name, dialogResult,Scale);
		}

		#endregion


	}
}
