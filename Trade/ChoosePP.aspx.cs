using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Collections.Specialized;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class ChoosePP : V3.EntityPage
	{
		int SchDoc
		{
			get { return GetQueryStringIntParameter( "id" ); }
		}

		int Person1
		{
			get { return GetQueryStringIntParameter( "p1" ); }
		}

		int Person2
		{
			get { return GetQueryStringIntParameter( "p2" ); }
		}

		int Valuta
		{
			get { return GetQueryStringIntParameter( "v" ); }
		}

		int Dogovor
		{
			get { return GetQueryStringIntParameter( "dog" ); }
		}

		string DateDoc
		{
			get
			{
				if (Request.QueryString["d"]==null)  return "";
				if(!Regex.IsMatch(Request.QueryString["d"],"^\\d+$",RegexOptions.IgnoreCase)) return "";
				return Request.QueryString["d"];
			}
		}

		string DocItems
		{
			get
			{
				if (Request.QueryString["pl"]==null)  return "";
				return Request.QueryString["pl"];
			}
		}


		string _checkedItems="";
		string _showFilter="0";


		protected override void V3_Init()
		{
			base.V3_Init ();
			if (!postRequest) _checkedItems=DocItems;

		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "CheckItem": CheckItem(ElCmd.GetAttribute("arg0"),ElCmd.GetAttribute("arg1")); break;
				case "ShowFilter": ShowFilter(); break;
				case "ShowDetails": ShowDetails(ElCmd.GetAttribute("arg0")); break;
				case "Accept": Accept();break;
				case "RefreshGrid":V3CS_RefreshDataGrid(); break;
				default: base.V3_ProcessClientCommand (name); break;
			}

		}

		protected override void V3_LoadState()
		{
			base.V3_LoadState ();
			_checkedItems=El.GetAttribute("chItm");
			_showFilter=El.GetAttribute("shF");

		}

		protected override void V3_SaveState()
		{
			base.V3_SaveState ();
			El.SetAttribute("chItm",_checkedItems);
			El.SetAttribute("shF",_showFilter);
		}


		protected void Accept()
		{
			V3CS_Close(_checkedItems);
		}


		private void ShowDetails(string _id)
		{

			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDetails(w,_id);
			JS.Write(@"
	document.getElementById('div"+_id+@"').style.display='block';
	document.getElementById('div"+_id+@"').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderDetails(System.IO.TextWriter w, string _id)
		{
			w.Write("<table width='450px'>");
			w.Write("<tr>");
				w.Write("<td align='right'>");
					w.Write(@"<a href='#' onclick=""document.getElementById('div{0}').style.display='none';"">",_id);
					w.Write("<img src='/styles/cancel.gif' border=0/>");
					w.Write("</a>");
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
				w.Write("<td>");
					RenderDocDetails(w,_id);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("</table>");
		}

		protected void RenderDocDetails(System.IO.TextWriter w, string _id)
		{
			V2.Docs.Doc d=new V2.Docs.Doc(_id);
			if (d.Unavailable)
			{
				w.Write("Документ с кодом {0} не доступен.");
				return;
			}
			if (d.DataUnavailable)
			{
				w.Write("Документ с кодом {0} не имеет электронной формы.");
				return;
			}

			if (d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie))
				{RenderDocPPDetails(w, _id); return;}

			if (d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._Swift))
				{RenderDocSwiftDetails(w, _id); return;}

		}

		protected void RenderDocPPDetails(System.IO.TextWriter w, string _id)
		{
			V2.Docs.Payments.PP pp= new V2.Docs.Payments.PP(_id);

			w.Write("<table width='100%'>");
			w.Write("<tr>");
				w.Write("<td noWrap colspan=2>");
					RenderLinkDoc(w,_id);
						w.Write(pp.FullName);
					RenderLinkEnd(w);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
				w.Write("<td noWrap valign='top'>");
					w.Write(pp.PlatelschikField._Name+":");
				w.Write("</td>");
				w.Write("<td width='100%'>");
				if (pp._PlatelschikName.Length>0)
				{
					RenderLinkPerson(w, pp._Platelschik);
					w.Write(pp._PlatelschikName);
					RenderLinkEnd(w);
				}
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
				w.Write("<td noWrap valign='top'>");
					w.Write(pp.PoluchatelField._Name+":");
				w.Write("</td>");
				w.Write("<td width='100%'>");
					if (pp._PoluchatelName.Length>0)
					{
						RenderLinkPerson(w, pp._Poluchatel);
						w.Write(pp._PoluchatelName);
						RenderLinkEnd(w);
					}
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
				w.Write("<td noWrap valign='top'>");
					w.Write(pp.SummaField._Name+":");
				w.Write("</td>");
				w.Write("<td width='100%'>");
					RenderNumber(w,pp._Summa,2);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
				w.Write("<td noWrap valign='top'>");
					w.Write(pp.ValyutaField._Name+":");
				w.Write("</td>");
				w.Write("<td width='100%'>");
					if (pp._Valyuta.Length>0)
					{
						RenderLinkResource(w, pp._Valyuta);
						w.Write(new V2.Resources.Resource(pp._Valyuta)._Name);
						RenderLinkEnd(w);
					}

				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
				w.Write("<td noWrap valign='top'>");
					w.Write("Основания платежа:");
				w.Write("</td>");
				w.Write("<td width='100%' nowrap>");
					RenderDocOsnDetails(w,pp);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("<tr>");
				w.Write("<td noWrap valign='top'>");
					w.Write(pp.NaznachenieField._Name+":");
				w.Write("</td>");
				w.Write("<td width='100%'>");
					w.Write(pp._Naznachenie);
				w.Write("</td>");
			w.Write("</tr>");
			w.Write("</table>");

		}

		protected void RenderDocSwiftDetails(System.IO.TextWriter w, string _id)
		{
			V2.Docs.Payments.SWIFT sw=new V2.Docs.Payments.SWIFT(_id);

			w.Write(sw._Naznachenie);
		}


		private void RenderDocOsnDetails(System.IO.TextWriter w, V2.Docs.Doc d)
		{
			V2.Docs.Doc osn=null;
			if (d._BaseDocsAll.Length==0) return;
			StringCollection col= Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(d._BaseDocsAll);
			for(int i=0; i<col.Count;i++)
			{
				osn=new V2.Docs.Doc(col[i]);
				if (osn.Unavailable) continue;

				RenderLinkDoc(w, col[i]);
				w.Write(osn.FullName);
				RenderLinkEnd(w);
				w.Write("<br>");
			}
		}


		void V3CS_RefreshDataGrid()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderDataGrid(w);
			JS.Write("document.getElementById('divDG').innerHTML={0};",AddJSArg(w.ToString()));
		}


		protected void RenderDataGrid(System.IO.TextWriter w)
		{
			DataTable dt=GetData();

			DataRow dr=null;

			w.Write("<table width='100%'>");
			w.Write("<tr class='gridHeader'>");
				w.Write("<td>");
					w.Write("&nbsp;");
				w.Write("</td>");
				w.Write("<td noWrap colspan=2>");
					w.Write("Платежный документ");
				w.Write("</td>");
				w.Write("<td>");
					w.Write("Описание");
				w.Write("</td>");
				w.Write("<td>");
					w.Write("Неучтенная сумма");
					w.Write("(");
						RenderLinkResource(w,Valuta.ToString());
						w.Write(new V2.Resources.Resource(Valuta.ToString())._Name);
						RenderLinkEnd(w);
					w.Write(")");
				w.Write("</td>");
			w.Write("</tr>");
			for(int i=0;i<dt.Rows.Count; i++)
			{
				dr=dt.Rows[i];
				w.Write("<tr class='gridItem'>");

					w.Write("<td width='25px'>");
								w.Write(@"<input type='checkbox' id=""doc"+ dr["КодДокумента"].ToString()
									+ @""" " + CheckedItem(dr["КодДокумента"].ToString()) + @" onclick=""doSrvCmd('CheckItem'," + dr["КодДокумента"].ToString() + @",this.checked?1:0);"">");

					w.Write("</td>");
					w.Write("<td width='25px' align='center'>");
						w.Write("<table class='' border=0>");
							w.Write("<tr>");
								w.Write("<td valign='top'>");
									w.Write(@"<a href='#' onclick=""doSrvCmd('ShowDetails',{0});""><img src=""/styles/detail.gif"" border=0></a>",dr["КодДокумента"].ToString());
								w.Write("</td>");
								w.Write("<td valign='top'>");
									w.Write("<div id='div{0}' onmousedown='Move(this);' style='DISPLAY: none;BORDER: silver 1px ridge;BACKGROUND-COLOR: #ffffcc; position:absolute;overflow:auto;'>",dr["КодДокумента"].ToString());
									w.Write("</div>");
								w.Write("</td>");
							w.Write("</tr>");
						w.Write("</table>");
					w.Write("</td>");

					w.Write("<td>");
							SetFullName(w,
								dr["КодДокумента"].ToString(),
								dr["ТипДокумента"].ToString(),
								dr["НомерДокумента"].Equals(DBNull.Value)?"":dr["НомерДокумента"].ToString(),
								dr["ДатаДокумента"].Equals(DBNull.Value)?"":((DateTime)dr["ДатаДокумента"]).ToString("yyyyMMdd"));
					w.Write("</td>");
					w.Write("<td>");
							if (dr["Описание"].Equals(""))
								w.Write("&nbsp;");
							else
								w.Write(dr["Описание"].ToString());
					w.Write("</td>");
					w.Write("<td align='right' noWrap>");
							RenderNumber(w,dr["Переплата"].ToString(),2);
					w.Write("</td>");

				w.Write("</tr>");
			}
			w.Write("</table>");
		}


		private string CheckedItem(string _id)
		{
			if (_checkedItems.Length==0) return "";
			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_checkedItems);
			for(int i=0; i<col.Count; i++)
				if (col[i].Equals(_id)) return "checked";

			return "";

		}

		public void SetFullName(System.IO.TextWriter w, string _ID, string _Type, string _Number, string _Date)
		{

			System.Text.StringBuilder b = new System.Text.StringBuilder();
			if (_ID.Length>0) b.Append(_ID + ":");
			if (_Type.Length>0) b.Append(_Type);
			if (_Number.Length>0) b.Append(" № "+_Number);
			if (_Date.Length>0) b.Append(" от "+  Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_Date).ToString("dd.MM.yyyy"));

			RenderLinkDoc(w,_ID);
			w.Write(b.ToString());
			RenderLinkEnd(w);
		}
		DataTable GetData()
		{
			DataTable dt=new DataTable();
			SqlDataAdapter da=null;

			try
			{
				da=new SqlDataAdapter(@"
SET NOCOUNT ON
DECLARE @ВсеПлатежки TABLE(КодДокумента int PRIMARY KEY, КодТипаДокумента int, ТипДокумента nvarchar(100),
				НомерДокумента nvarchar(50), ДатаДокумента datetime,
				Описание nvarchar(300), Сумма money)

--получаем весь список платежных документов по предоплате, удовлетворяющих указанныи уславиям
INSERT @ВсеПлатежки
SELECT 	ДД._КодДокумента КодДокумента,
	ТД.КодТипаДокумента,
	ТД.ТипДокумента,
	ДД.НомерДокумента,
	ДД.ДатаДокумента,
	ДД.Описание,
	ДД.Money1
FROM vwДокументыДокументыДанные ДД (nolock)
	INNER JOIN ТипыДокументов ТД ON ДД.КодТипаДокумента=ТД.КодТипаДокумента
WHERE ДД.КодТипаДокумента=2066
	AND ДД.КодЛица1=@Person2
	AND ДД.КодЛица2=@Person1
	AND ДД.КодРесурса1=@Valuta
	AND ДД.ДатаДокумента<=@DateDoc
	AND EXISTS(SELECT * FROM vwСвязиДокументов СД (nolock)
					INNER JOIN vwДокументы Д (nolock) ON СД.КодДокументаОснования=Д.КодДокумента
			 WHERE Д.КодТипаДокумента=2283 --предоплата
				AND КодДокументаВытекающего=ДД._КодДокумента)
	AND EXISTS(SELECT * FROM vwСвязиДокументов СД (nolock)
			WHERE КодДокументаОснования=@Dogovor
				AND КодДокументаВытекающего=ДД._КодДокумента
			)
--получаем список счетов/инвойсов для списка платежных документов

DECLARE @ПлатежкиСФ TABLE (КодПД int, ДатаПД datetime, СуммаПД money, КодСФ int, ДатаСФ datetime, КодОсн int, СуммаОсн money)
INSERT @ПлатежкиСФ
SELECT  ПД.КодДокумента КодПД, ПД.ДатаДокумента, ПД.Сумма СуммаПД, СФ.КодСФ, СФ.ДатаДокумента ДатаСФ, СФ.КодОсн, СуммаОсн
FROM @ВсеПлатежки ПД
LEFT JOIN (SELECT СФ.КодДокумента КодСФ, СФ.ДатаДокумента, СД_СФ.КодДокументаОснования КодПД, ОСН.КодДокумента КодОСН, ROUND(ISNULL(ОСН.Money1,0) * ISNULL(ОСН.Decimal1,1),2) СуммаОсн
		FROM vwДокументыДокументыДанные СФ (nolock)
			INNER JOIN vwСвязиДокументов СД_СФ (nolock) ON СФ.КодДокумента=СД_СФ.КодДокументаВытекающего
			INNER JOIN vwСвязиДокументов СД_ОСН (nolock) ON СФ.КодДокумента=СД_ОСН.КодДокументаВытекающего
			INNER JOIN vwДокументыДокументыДанные ОСН (nolock) ON ОСН.КодДокумента=СД_ОСН.КодДокументаОснования
		WHERE СД_СФ.КодПоляДокумента IS NOT NULL AND СД_ОСН.КодПоляДокумента IS NOT NULL
			AND СФ.КодТипаДокумента=2070 AND ОСН.КодТипаДокумента IN(2145,2078,2176)
			AND СФ.КодЛица1=@Person1 AND СФ.КодЛица2=@Person2 AND СФ.КодРесурса1=@Valuta) СФ ON ПД.КодДокумента=СФ.КодПД

DECLARE @ПлатежкиСФCalc TABLE (Код int PRIMARY KEY IDENTITY(1,1), КодПД int, ДатаПД datetime, СуммаПД money, КодСФ int, ДатаСФ datetime, КодОсн int, СуммаОсн money, Закрыто int)
INSERT @ПлатежкиСФCalc SELECT КодПД, ДатаПД, СуммаПД, КодСФ, ДатаСФ, КодОсн, СуммаОсн, NULL FROM @ПлатежкиСФ ORDER BY ДатаПД, ДатаСФ, КодПД

--SELECT * FROM @ПлатежкиСФCalc ORDER BY ДатаПД, ДатаСФ, КодПД

-- 0-закрыто в 0, 1-закрыто(осталось сф), 2-не закрыто(осталсь пд), NULL-нечем закрывать
DECLARE @Код int, @КодПД int, @КодСФ int, @СуммаПД money, @СуммаОсн money, @Закрыто int
SET @Код = 0

WHILE EXISTS(SELECT * FROM @ПлатежкиСФCalc WHERE Код>@Код)
BEGIN
	SET @Код=@Код+1
	SELECT @КодПД=КодПД, @КодСФ=КодСФ, @СуммаПД=СуммаПД, @СуммаОсн=СуммаОсн FROM @ПлатежкиСФCalc WHERE Код=@Код AND СуммаОсн>0
	IF @@ROWCOUNT=0 CONTINUE

	IF @СуммаОсн>=@СуммаПД
	BEGIN
		UPDATE @ПлатежкиСФCalc SET Закрыто = CASE WHEN @СуммаОсн=@СуммаПД THEN 0 ELSE 1 END, СуммаПД=0, СуммаОсн=@СуммаОсн-@СуммаПД WHERE Код=@Код
		UPDATE @ПлатежкиСФCalc SET СуммаОсн=@СуммаОсн-@СуммаПД WHERE Код>=@Код AND КодСФ=@КодСФ
		UPDATE @ПлатежкиСФCalc SET СуммаПД=0 WHERE Код>=@Код AND КодПД=@КодПД
	END
	ELSE
	BEGIN
		UPDATE @ПлатежкиСФCalc SET Закрыто = 2, СуммаПД=@СуммаПД-@СуммаОсн, СуммаОсн=0 WHERE Код=@Код
		UPDATE @ПлатежкиСФCalc SET СуммаОсн=0 WHERE Код>=@Код AND КодСФ=@КодСФ
		UPDATE @ПлатежкиСФCalc SET СуммаПД=@СуммаПД-@СуммаОсн WHERE Код>=@Код AND КодПД=@КодПД
	END
END

--SELECT * FROM @ПлатежкиСФCalc ORDER BY ДатаПД, ДатаСФ, КодПД

SELECT КодДокумента, КодТипаДокумента, ТипДокумента, НомерДокумента, ДатаДокумента, Описание, MAX(Переплата) Переплата
FROM (	SELECT ВП.КодДокумента, ВП.КодТипаДокумента, ВП.ТипДокумента, ВП.НомерДокумента, ВП.ДатаДокумента, ВП.Описание, MIN(СуммаПД) Переплата
	FROM @ВсеПлатежки ВП
		INNER JOIN @ПлатежкиСФCalc ПСФ ON ВП.КодДокумента=ПСФ.КодПД
	GROUP BY ВП.КодДокумента, ВП.КодТипаДокумента, ВП.ТипДокумента, ВП.НомерДокумента, ВП.ДатаДокумента, ВП.Описание
	HAVING (MAX(ISNULL(ПСФ.Закрыто,3))>1 AND MIN(СуммаПД)>0)
	UNION
	SELECT ВП.КодДокумента, ВП.КодТипаДокумента, ВП.ТипДокумента, ВП.НомерДокумента, ВП.ДатаДокумента, ВП.Описание, 0 Переплата
	FROM @ВсеПлатежки ВП
		INNER JOIN @ПлатежкиСФCalc ПСФ ON ВП.КодДокумента=ПСФ.КодПД
	WHERE  КодСФ=@SchDoc) X
GROUP BY КодДокумента, КодТипаДокумента, ТипДокумента, НомерДокумента, ДатаДокумента, Описание",Kesco.Lib.Web.Config.Settings.DS_document);
				da.SelectCommand.Parameters.Add("@Person1",Person1);
				da.SelectCommand.Parameters.Add("@Person2",Person2);
				da.SelectCommand.Parameters.Add("@Valuta",Valuta);
				da.SelectCommand.Parameters.Add("@DateDoc",DateDoc);
				da.SelectCommand.Parameters.Add("@Dogovor",Dogovor);
				da.SelectCommand.Parameters.Add("@SchDoc",SchDoc);

				da.Fill(dt);
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			return dt;
		}


		private void CheckItem(string _Id, string _Check)
		{
			StringCollection col=Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_checkedItems);
			if (_Check.Equals("1"))
				col.Add(_Id);
			else
				for(int i=col.Count-1; i>=0; i--)
					if (col[i].Equals(_Id)) col.RemoveAt(i);

			_checkedItems = Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}


		protected void RenderCheckItems(System.IO.TextWriter w)
		{
			w.Write(_checkedItems);
		}


		private void ShowFilter()
		{
			if (_showFilter.Equals("1")) _showFilter="0";
			else _showFilter="1";
			V3CS_RefreshFilter();
		}

		void V3CS_RefreshFilter()
		{
			System.IO.StringWriter w = new System.IO.StringWriter();
			RenderFilter(w);
			JS.Write("if (document.getElementById('spFilter')) document.getElementById('spFilter').style.display='{0}';",_showFilter.Equals("1")?"block":"none");
			JS.Write("document.getElementById('spFilter').innerHTML={0};",AddJSArg(w.ToString()));
		}
		protected void RenderFilter(System.IO.TextWriter w)
		{
			if (_showFilter.Equals("0")) {w.Write("&nbsp;"); return;}
			V2.Person p=null;
			w.Write("<table>");
				w.Write("<tr>");
					w.Write("<td colspan=2>");
						w.Write("Платежные документы отбраны по следующим критериям:");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr>");
					w.Write("<td style='PADDING-LEFT:10px;'>");
						w.Write("Плательщик:");
					w.Write("</td>");
					w.Write("<td width='100%'>");
						if (Person2!=0)
						{
							p=new V2.Person(Person2.ToString());
							if (p.Unavailable) w.Write("#"+Person2);
							else
							{
								RenderLinkPerson(w,Person2.ToString());
								w.Write(p._Name);
								RenderLinkEnd(w);
							}
						}
						else w.Write("<color=red>не указано</color>");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr>");
					w.Write("<td style='PADDING-LEFT:10px;'>");
						w.Write("Получатель:");
					w.Write("</td>");
					w.Write("<td width='100%'>");
						if (Person1!=0)
						{
							p=new V2.Person(Person1.ToString());
							if (p.Unavailable) w.Write("#"+Person1);
							else
							{
								RenderLinkPerson(w,Person1.ToString());
									w.Write(p._Name);
								RenderLinkEnd(w);
							}
						}
						else w.Write("<color=red>не указано</color>");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr>");
					w.Write("<td style='PADDING-LEFT:10px;'>");
						w.Write("Валюта:");
					w.Write("</td>");
					w.Write("<td width='100%'>");
						if (Valuta!=0)
						{
							V2.Resources.Resource r=new V2.Resources.Resource(Valuta.ToString());
							if (r.Unavailable) w.Write("#"+Valuta);
							else
							{
								RenderLinkResource(w,Valuta.ToString());
								w.Write(r._Name);
								RenderLinkEnd(w);
							}
						}
						else w.Write("<color=red>нетуказано</color>");
					w.Write("</td>");
				w.Write("</tr>");
				w.Write("<tr>");
					w.Write("<td style='PADDING-LEFT:10px;'>");
						w.Write("Договор:");
					w.Write("</td>");
					w.Write("<td width='100%'>");
							if (Dogovor!=0)
							{
								V2.Docs.Doc d=new V2.Docs.Doc(Dogovor.ToString());
								if (d.Unavailable) w.Write("#"+Valuta);
								else
								{
									RenderLinkDoc(w,Dogovor.ToString());
									w.Write(d.FullName);
									RenderLinkEnd(w);
								}
							}
							else w.Write("<color=red>не указано</color>");
					w.Write("</td>");
				w.Write("</tr>");
					w.Write("<tr>");
					w.Write("<td style='PADDING-LEFT:10px;' nowrap>");
						w.Write("Дата документа <=:");
					w.Write("</td>");
					w.Write("<td width='100%'>");
						if (DateDoc.Length>0)
								w.Write(Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(DateDoc).ToString("dd.MM.yyyy г."));
						else w.Write("<color=red>нет указано</color>");
					w.Write("</td>");
				w.Write("</tr>");
			w.Write("</table>");

		}

	}
}
