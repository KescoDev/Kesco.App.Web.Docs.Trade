using Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.MRIS;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;

using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using V4 = Kesco.Lib.Web.DataObjectModel.Web.V4;


namespace Trade
{
	public partial class NakladnayaSigned : V3.DocPage
	{
		protected V2.Docs.SCH.Nakladnaya ttn;

		/// <summary>
		/// Словарь, выдающий сообщения на локальном языке
		/// </summary>
		protected ResourceManager resx = new ResourceManager("Trade.Nakladnaya", Assembly.GetExecutingAssembly());

		bool IsResourceView
		{
			get
			{
				return bool.Parse(El.GetAttribute("ISRES"));
			}
			set
			{
				El.SetAttribute("ISRES", value.ToString());
			}
		}

		protected override bool CopyDataFrom(string _doc)
		{
			_doc = "Nakladnaya.aspx?parentid=" + ttn._ID;
			return true;
		}

		protected override void CreateDoc(ref V2.Docs.Doc doc)
		{
			doc = ttn = new V2.Docs.SCH.Nakladnaya(EntityID.ToString());
		}

		protected override void V3_Init()
		{
			base.V3_Init();

			if (!postRequest && DocEditable)
				Response.Redirect("Nakladnaya.aspx" + Request.Url.Query, false);

			//Pager
			Pager.CurrentPageChanged += new EventHandler(Pager_CurrentPageChanged);
			Pager.RowsPerPageChanged += new EventHandler(Pager_RowsPerPageChanged);

			if (!postRequest)
			{
				IsResourceView = true;

				Pager.RowsPerPage = 20;
				Pager.CurrentPageNumber = 1;
				Pager.MaxPageNumber = (ttn.MrisSales.Length / Pager.RowsPerPage) + ((ttn.MrisSales.Length % Pager.RowsPerPage) == 0 ? 0 : 1);
				Pager.SetDisabled(false);
			}

			this.url4copy = "Nakladnaya.aspx";
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "EditPosition":
					EditPosition(
											ElCmd.GetAttribute("arg0"),     //Индекс
											ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null //dialogResult
											);
					break;
				case "EditPositionUsl":
					EditPositionUsl(
											ElCmd.GetAttribute("arg0"),     //Индекс
											ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null //dialogResult
											);
					break;

				case "DistribSale":
					DistribSale(ElCmd.GetAttribute("arg0"), ElCmd.HasAttribute("arg1") ? ElCmd.GetAttribute("arg1") : null);//dialogResult);
					break;
				case "ShowResource":
					this.IsResourceView = ElCmd.GetAttribute("arg0") == "0" ? true : false;
					RefreshPosition();
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		private void RefreshPosition()
		{
			StringWriter ws = new StringWriter();
			HtmlTextWriter w = new HtmlTextWriter(ws);
			RenderMrisDetails(w);
			this.RenderDiv(ws.ToString(), "divPos");
		}


		protected void RenderData(TextWriter w)
		{
			HtmlTextWriter h = new HtmlTextWriter(w);

			h.RenderBeginTag("table");
			RenderMain(h);
			h.RenderEndTag();
			StartRenderVariablePart(w, 100, 0, 60);
		}


		void RenderMain(HtmlTextWriter w)
		{
			RenderDocName(w);

			RenderFakturaInvoice(w);
			RenderCorrectingDoc(w);

			RenderDateProvodki(w);
			RenderValuta(w);
			RenderPostavschik(w);
			RenderPlatelschik(w);
			RenderDogovor(w);
			RenderPrilozhenie(w);
			RenderZvkB(w);
			RenderAkkred(w);
			RenderBillOfLading(w);

			RenderSchetPred(w);
			RenderPlatezhki(w);

			RenderGO(w);
			RenderGP(w);
			RenderPrimechanie(w);
			RenderMris(w);
			RenderUsl(w);

			RenderFormula(w);
			RenderKurs(w);

			RenderItogo(w);
			RenderTransport(w);

			//RenderDescription(w);
		}


		void RenderSpanHeaderTag(HtmlTextWriter w, string _val)
		{
			w.AddAttribute("class", "HG");
			w.AddStyleAttribute("width", "100%");
			w.RenderBeginTag("span");
			w.Write(_val);
			w.RenderEndTag();
		}


		void RenderGroupHeader(HtmlTextWriter w, string _label, string _colspan, string _bgColor)
		{
			w.Write("<tr>");
			w.Write("<td noWrap {0} style=\"{1}\">", (_colspan.Length > 0) ? "colspan=" + _colspan : "", (_bgColor.Length > 0) ? "BACKGROUND-COLOR:" + _bgColor : "");
			w.Write(_label);
			w.Write("</td>");
			w.Write("</tr>");
		}


		void RenderDocName(HtmlTextWriter w)
		{
			if (ttn.New || IsPrintVersion || doc._Name.Length == 0)
				return;
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, rc4DocPage.GetString("lblDocName") + ":");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, doc._Name);
			w.RenderEndTag();
			w.RenderEndTag();
		}


		void RenderFakturaInvoice(HtmlTextWriter w)
		{
			if (ttn.New || IsPrintVersion)
				return;
			w.RenderBeginTag("tr");
			w.AddAttribute("noWrap", "");
			w.AddAttribute("colspan", "2");
			w.RenderBeginTag("td");
			w.RenderEndTag();
			w.RenderEndTag();
		}


		void RenderCorrectingDoc(HtmlTextWriter w)
		{
			if (ttn._CorrectingDoc.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.RenderBeginTag("td");
				RenderSpanHeaderTag(w, ttn.CorrectingDocField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				if (ttn.CorrectingDoc.Unavailable)
					RenderSpanHeaderTag(w, "#" + ttn._CorrectingDoc);
				else
				{
					RenderLinkDoc(w, ttn._CorrectingDoc);
					RenderSpanHeaderTag(w, ttn.CorrectingDoc.FullName);
					RenderError(w, ttn.PreRender_BaseDoc(ttn.CorrectingDoc));
					RenderLinkEnd(w);
				}
				w.RenderEndTag();
				w.RenderEndTag();
			}

			if (ttn.IsCorrected)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("noWrap", "");
				w.AddAttribute("colspan", "2");
				w.RenderBeginTag("td");
				w.Write(MSG_CorrectedWith);
				if (ttn.CorrectingSequelDoc.Unavailable)
					RenderSpanHeaderTag(w, "#" + ttn.CorrectingSequelDoc);
				else
				{
					RenderLinkDoc(w, ttn._CorrectingSequelDoc);
					w.Write(IsRusLocal ? ttn.CorrectingSequelDoc.FullName : ttn.CorrectingSequelDoc.FullNameEng);
					RenderLinkEnd(w);
				}
				w.RenderEndTag();
				w.RenderEndTag();
			}
		}


		void RenderDateProvodki(HtmlTextWriter w)
		{
			//Дата проводки
			w.RenderBeginTag("tr");
			w.AddAttribute("noWrap", "");
			w.RenderBeginTag("td");
			w.Write(ttn.DateProvodkiField.Name + ":");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			w.Write((ttn._DateProvodki.Length > 0) ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(ttn._DateProvodki).ToString("dd.MM.yyyy") : "");
			w.RenderEndTag();
			w.RenderEndTag();
		}


		void RenderValuta(HtmlTextWriter w)
		{
			//Валюта
			w.RenderBeginTag("tr");
			w.AddAttribute("noWrap", "");
			w.RenderBeginTag("td");
			w.Write(ttn.CurrencyField.Name + ":");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			w.Write((ttn._Currency.Length > 0) ? ttn.Currency._Name : "");
			w.RenderEndTag();
			w.RenderEndTag();
		}

		void RenderPostavschik(HtmlTextWriter w)
		{
			//Поставщик
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, ttn.PostavschikField.Name + ":");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			RenderLinkPerson(w, ttn._Postavschik);
			RenderSpanHeaderTag(w, ttn._PostavschikData);
			RenderLinkEnd(w);
			RenderError(w, ttn.PreRender_Postavschik());
			if (ttn._PostavschikAddress.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.PostavschikAddressField.Name + ":");
				w.Write(ttn._PostavschikAddress);
			}
			if (ttn._PostavschikOKPO.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.PostavschikOKPOField.Name + ":");
				w.Write(ttn._PostavschikOKPO);
			}
			if (ttn._PostavschikBSData.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.PostavschikBSDataField.Name + ":");
				RenderLinkSklad(w, ttn._PostavschikBS);
				w.Write(ttn._PostavschikBSData);
				RenderLinkEnd(w);
				RenderError(w, ttn.PreRender_PostavschikBS());
			}
			if (ttn._SignSupervisor.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.SignSupervisorField.Name + ": ");
				w.Write(ttn._SignSupervisor);
				w.Write(" &nbsp;" + ttn._SignSupervisorPost);

			}
			if (ttn._SignBuhgalter.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.SignBuhgalterField.Name + ": ");
				w.Write(ttn._SignBuhgalter);
				w.Write(" &nbsp;" + ttn._SignBuhgalterPost);
			}
			if (ttn._SignOtpustil.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.SignOtpustilField.Name + ": ");
				w.Write(ttn._SignOtpustil);
				w.Write(" &nbsp;" + ttn._SignOtpustilPost);
			}

			w.RenderEndTag();
			w.RenderEndTag();
		}
		void RenderPlatelschik(HtmlTextWriter w)
		{
			//Плательщик
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, ttn.PlatelschikField.Name + ":");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			RenderLinkPerson(w, ttn._Platelschik);
			RenderSpanHeaderTag(w, ttn._PlatelschikData);
			RenderLinkEnd(w);
			RenderError(w, ttn.PreRender_Platelschik());
			if (ttn._PlatelschikAddress.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.PlatelschikAddressField.Name + ":");
				w.Write(ttn._PlatelschikAddress);
			}
			if (ttn._PlatelschikOKPO.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.PlatelschikOKPOField.Name + ":");
				w.Write(ttn._PlatelschikOKPO);
			}
			if (ttn._PlatelschikBSData.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.PlatelschikBSDataField.Name + ":");
				RenderLinkSklad(w, ttn._PlatelschikBS);
				w.Write(ttn._PlatelschikBSData);
				RenderLinkEnd(w);
				RenderError(w, ttn.PreRender_PlatelschikBS());
			}
			w.RenderEndTag();
			w.RenderEndTag();
		}


		void RenderDogovor(HtmlTextWriter w)
		{
			//Договор
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, ttn.DogovorField.Name + ":");
			w.RenderEndTag();
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			w.AddAttribute("width", "100%");
			w.AddAttribute("cellpadding", "0");
			w.AddAttribute("cellspacing", "0");
			w.RenderBeginTag("table");
			w.RenderBeginTag("tr");
			w.RenderBeginTag("td");
			RenderAdvIcons(w);
			w.RenderEndTag();
			w.AddAttribute("width", "100%");
			w.RenderBeginTag("td");
			if (ttn._Dogovor.Length == 0 || ttn.Dogovor.Unavailable)
				RenderSpanHeaderTag(w, ttn._DogovorText);
			else
			{
				RenderLinkDoc(w, ttn._Dogovor);
				RenderSpanHeaderTag(w, ttn._DogovorText);
				RenderLinkEnd(w);
			}
			w.RenderEndTag();
			w.RenderEndTag();
			w.RenderEndTag();
			RenderError(w, ttn.PreRender_Dogovor());
			w.RenderEndTag();
			w.RenderEndTag();

			RenderDogovorKurator(w);
		}

		void RenderAdvIcons(HtmlTextWriter w)
		{
			NameValueCollection AdvIconsCollection = new NameValueCollection();
			V2.Docs.Doc.FillAdvIcons(ttn._Dogovor, AdvIconsCollection);
			string s = "";
			foreach (string key in AdvIconsCollection.AllKeys)
				s += string.Format("<img src=\"\\styles\\{0}\" title=\"{1}\" border=\"0\"/>", key, AdvIconsCollection.Get(key));

			if (s.Length > 0)
				w.Write("<nobr>{0}</nobr>", s);

		}


		protected void RenderDogovorKurator(HtmlTextWriter w)
		{
			if (ttn._Dogovor.Length == 0 || ttn.Dogovor.Unavailable || ttn.Dogovor.DataUnavailable)
				return;
			if (ttn.Dogovor._Kurator.Length == 0 || ttn.Dogovor.Kurator.Unavailable)
				return;

			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			w.Write("&nbsp;");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			w.Write("<nobr>Куратор:");
			RenderEmployee(w, ttn.Dogovor.Kurator);
			w.Write("</nobr>");
			w.RenderEndTag();
			w.RenderEndTag();
		}

		void RenderPrilozhenie(HtmlTextWriter w)
		{
			//Приложение
			if (ttn._Prilozhenie.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("class", "HeaderGroup");
				w.RenderBeginTag("td");
				w.Write(ttn.PrilozhenieField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				if (ttn.Prilozhenie.Unavailable)
					w.Write("#" + ttn._Prilozhenie);
				else
				{
					RenderLinkDoc(w, ttn._Prilozhenie);
					w.Write(ttn.Prilozhenie.FullName);
					RenderLinkEnd(w);
				}
				RenderError(w, ttn.PreRender_Prilozhenie());
				w.RenderEndTag();

				w.RenderEndTag();
			}
		}


		void RenderZvkB(HtmlTextWriter w)
		{
			if (ttn._ZvkB.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("class", "HeaderGroup");
				w.RenderBeginTag("td");
				RenderSpanHeaderTag(w, ttn.ZvkBField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				if (ttn.ZvkB.Unavailable)
					RenderSpanHeaderTag(w, "#" + ttn._ZvkB);
				else
				{
					RenderLinkDoc(w, ttn._ZvkB);
					RenderSpanHeaderTag(w, ttn.ZvkB.FullName);
					RenderLinkEnd(w);
				}
				RenderError(w, ttn.PreRender_BaseDoc(ttn.ZvkB));
				w.RenderEndTag();

				w.RenderEndTag();
			}
		}


		void RenderAkkred(HtmlTextWriter w)
		{
			if (ttn._Akkred.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("class", "HeaderGroup");
				w.RenderBeginTag("td");
				RenderSpanHeaderTag(w, ttn.AkkredField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				if (ttn.Akkred.Unavailable)
					RenderSpanHeaderTag(w, "#" + ttn._Akkred);
				else
				{
					RenderLinkDoc(w, ttn._Akkred);
					RenderSpanHeaderTag(w, ttn.Akkred.FullName);
					RenderLinkEnd(w);
				}
				RenderError(w, ttn.PreRender_BaseDoc(ttn.Akkred));
				w.RenderEndTag();

				w.RenderEndTag();
			}
		}


		void RenderBillOfLading(HtmlTextWriter w)
		{
			if (ttn._BillOfLading.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("class", "HeaderGroup");
				w.RenderBeginTag("td");
				RenderSpanHeaderTag(w, ttn.BillOfLadingField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				if (ttn.BillOfLading.Unavailable)
					RenderSpanHeaderTag(w, "#" + ttn._BillOfLading);
				else
				{
					RenderLinkDoc(w, ttn._BillOfLading);
					RenderSpanHeaderTag(w, ttn.BillOfLading.FullName);
					RenderLinkEnd(w);
				}
				RenderError(w, ttn.PreRender_BaseDoc(ttn.BillOfLading));
				w.RenderEndTag();

				w.RenderEndTag();
			}
		}


		void RenderSchetPred(HtmlTextWriter w)
		{
			if (ttn._SchetPred.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("class", "HeaderGroup");
				w.RenderBeginTag("td");
				RenderSpanHeaderTag(w, ttn.SchetPredField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");

				foreach (V2.Docs.Doc pred in ttn.SchetPred)
				{
					w.RenderBeginTag("div");
					if (pred.Unavailable)
						RenderSpanHeaderTag(w, "#" + pred._ID);
					else
					{
						RenderLinkDoc(w, pred._ID);
						RenderSpanHeaderTag(w, pred.FullName);
						RenderLinkEnd(w);
						RenderError(w, ttn.PreRender_SchetPred(pred));
					}
					w.RenderEndTag();
				}
				w.RenderEndTag();

				w.RenderEndTag();
			}
		}


		void RenderPlatezhki(HtmlTextWriter w)
		{
			if (ttn._Platezhki.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("class", "HeaderGroup");
				w.RenderBeginTag("td");
				RenderSpanHeaderTag(w, ttn.PlatezhkiField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");

				foreach (V2.Docs.Doc pred in ttn.Platezhki)
				{
					w.RenderBeginTag("div");
					if (pred.Unavailable)
						RenderSpanHeaderTag(w, "#" + pred._ID);
					else
					{
						RenderLinkDoc(w, pred._ID);
						RenderSpanHeaderTag(w, pred.FullName);
						RenderLinkEnd(w);
						RenderError(w, ttn.PreRender_BaseDoc(pred));
					}
					w.RenderEndTag();
				}
				w.RenderEndTag();

				w.RenderEndTag();
			}
		}


		void RenderGO(HtmlTextWriter w)
		{
			//Грузоотправитель
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, ttn.GOPersonField.Name + ":");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			RenderLinkPerson(w, ttn._GOPerson);
			RenderSpanHeaderTag(w, ttn._GOPersonData);
			RenderLinkEnd(w);
			RenderError(w, ttn.PreRender_GOPerson());
			if (ttn._GOPersonOKPO.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GOPersonOKPOField.Name + ":");
				w.Write(ttn._GOPersonOKPO);
			}
			if (ttn._GOPersonWesel.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GOPersonWeselField.Name + ":");
				w.Write(ttn._GOPersonWesel);
			}
			if (ttn._GOPersonNote.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GOPersonNoteField.Name + ":");
				w.Write(ttn._GOPersonNote);
			}
			if (ttn._GOPersonBSData.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GOPersonBSField.Name + ":");
				RenderLinkSklad(w, ttn._GOPersonBS);
				w.Write(ttn._GOPersonBSData);
				RenderLinkEnd(w);
				RenderError(w, ttn.PreRender_GOPersonBS());
			}
			w.RenderEndTag();
			w.RenderEndTag();
		}
		void RenderGP(HtmlTextWriter w)
		{
			//Грузополучатель
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, ttn.GPPersonField.Name + ":");
			w.RenderEndTag();
			w.RenderBeginTag("td");
			RenderLinkPerson(w, ttn._GPPerson);
			RenderSpanHeaderTag(w, ttn._GPPersonData);
			RenderLinkEnd(w);
			RenderError(w, ttn.PreRender_GPPerson());
			if (ttn._GPPersonOKPO.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GPPersonOKPOField.Name + ":");
				w.Write(ttn._GPPersonOKPO);
			}
			if (ttn._GPPersonWesel.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GPPersonWeselField.Name + ":");
				w.Write(ttn._GPPersonWesel);
			}
			if (ttn._GPPersonNote.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GPPersonNoteField.Name + ":");
				w.Write(ttn._GPPersonNote);
			}
			if (ttn._GPPersonBSData.Length > 0)
			{
				w.Write("<br>");
				w.Write(ttn.GPPersonBSField.Name + ":");
				RenderLinkSklad(w, ttn._GPPersonBS);
				w.Write(ttn._GPPersonBSData);
				RenderLinkEnd(w);
				RenderError(w, ttn.PreRender_GPPersonBS());
			}
			w.RenderEndTag();
			w.RenderEndTag();
		}

		void RenderPrimechanie(HtmlTextWriter w)
		{
			//Примечание
			if (ttn._Primechanie.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.RenderBeginTag("td");
				w.Write(ttn.PrimechanieField.Name + ":<br>");
				w.Write("<span style=\"FONT-SIZE: 7pt\">(для печатных форм)</span>");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				w.Write(ttn._Primechanie);
				w.RenderEndTag();
				w.RenderEndTag();
			}
		}


		void RenderRadioButton(HtmlTextWriter wr)
		{
			RadioButton rb;

			rb = new RadioButton();
			rb.ID = "radioButton1";
			rb.GroupName = "gr1";
			rb.Checked = this.IsResourceView;
			rb.Text = "Перемещение по ресурсам";
			rb.Attributes["onclick"] = "doSrvCmd('ShowResource','0');";
			rb.RenderControl(wr);

			rb = new RadioButton();
			rb.ID = "radioButton2";
			rb.GroupName = "gr1";
			rb.Checked = !this.IsResourceView;
			rb.Text = "Перемещение по вагонам";
			rb.Attributes["onclick"] = "doSrvCmd('ShowResource','1');";
			rb.RenderControl(wr);
		}


		void RenderMris(HtmlTextWriter w)
		{
			//Продукты
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.AddAttribute("colspan", "2");
			w.RenderBeginTag("td");

			//w.RenderBeginTag("div");
			//w.AddAttribute("ID","divPos");
			w.Write("<div ID='divPos'>");
			RenderMrisDetails(w);
			//w.RenderEndTag();
			w.Write("</div>");
			w.RenderEndTag();
			w.RenderEndTag();
		}

		void RenderMrisDetails(HtmlTextWriter w)
		{
			if (ttn._MrisSales.Length == 0)
				return;

			RenderRadioButton(w);

			// месяц ресурса
			if (ttn._MonthResource.Length > 0)
			{
				w.Write("<div>");
				w.Write(ttn.MonthResourceField.Name + " : " + Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(ttn._MonthResource).ToString("MMMM yyyy г."));
				w.Write("</div>");
			}

			w.Write("<div>");
			RenderPostavschikSklad(w);
			w.Write("</div>");
			w.Write("<div>");
			RenderPlatelschikSklad(w);
			w.Write("</div>");

			ttn.RenderMrisDetailsStatic(w, IsResourceView, this, Pager);
		}


		void RenderUsl(HtmlTextWriter w)
		{
			//Услуги
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.AddAttribute("colspan", "2");
			w.RenderBeginTag("td");
			RenderUslDetails(w);
			w.RenderEndTag();
			w.RenderEndTag();
		}
		void RenderUslDetails(HtmlTextWriter w)
		{
			if (ttn._Usls.Length == 0)
				return;

			V2.Docs.USL.FactUsl[] sales = ttn.Usls;

			w.Write("<table style=\"WIDTH:100%;BORDER-COLOR:gray;BORDER-COLLAPSE: collapse;\" cellpadding=1 cellspacing=0 border=1>");
			w.Write(@"
				<tr style=""TEXT-ALIGN:center;"" class=""GridFirstRow GridRow HG"">
					<td class='GridFirstCell GridCell'>&nbsp;</td>
					<td class='GridCell'>Услуга</td>
					<td class='GridCell' title='поставщик является агентом'>П.А.</td>
					<td class='GridCell' title='плательщик является агентом'>Пл.А.</td>
					<td class='GridCell' noWrap>Кол-во</td>
					<td class='GridCell'>Ед.</td>
					<td class='GridCell' noWrap>Цена без НДС</td>
					<td class='GridCell'>%</td>
					<td class='GridCell' noWrap>Сумма без НДС</td>
					<td class='GridCell' noWrap>Сумма НДС</td>
					<td class='GridCell'>Всего</td>
				</tr>");

			NumberFormatInfo nfiDouble = (NumberFormatInfo)NumberFormatInfo.CurrentInfo.Clone();
			nfiDouble.CurrencySymbol = "";
			nfiDouble.CurrencyDecimalDigits = 0;

			int scale = ttn.CurrencyScale, maxScale = 4;

			foreach (V2.Docs.USL.FactUsl sl in sales)
			{
				if (sl._Resource.Length != 0)
					nfiDouble.CurrencyDecimalDigits = sl.Resource.GetScale4Unit(sl._Unit, 0);

				w.Write("<tr class=\"GridRow\">");
				w.Write("<td class='GridFirstCell GridCell HG'>");
				w.Write(@"<a href='#' onkeydown=""if(event.keyCode==13){");
				w.Write("event.returnValue=false;doSrvCmdAsync('EditPositionUsl','{0}');", sl._ID);
				w.Write("}");
				w.Write(@""" onclick=""doSrvCmdAsync('EditPositionUsl','{0}');""><IMG src=""/styles/editgray.gif"" tabindex='0' border=0/></a>", sl._ID);
				w.Write("</td>");

				w.Write("<td class=\"GridCell\">");
				if (sl._Resource.Length > 0)
				{
					RenderLinkResource(w, sl._Resource);
					w.Write(sl._ResourceRus);
					RenderLinkEnd(w);
				}
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\">");
				if (sl._Agent1.Equals("1"))
				{
					w.Write("<img src=\"/styles/ok.gif\" border=\"0\">");
				}
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\">");
				if (sl._Agent2.Equals("1"))
				{
					w.Write("<img src=\"/styles/ok.gif\" border=\"0\">");
				}
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");
				w.Write(sl._Kolichestvo.Length == 0 ? "" : sl.Kolichestvo.ToString("C", nfiDouble));
				w.Write("</td>");


				w.Write("<td class=\"GridCell\" align=\"center\" >");
				w.Write(sl._Unit.Length == 0 ? "" : HttpUtility.HtmlEncode(sl.Unit._SymbolRus));
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" noWrap align=\"right\">");
				RenderNumber(w, sl._CostOutNDS, scale, maxScale, " ");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"center\" >");


				var validatFrom = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtFrom);
				var validatTo = Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(sl.StavkaNDS._ValidAtFrom);
				var docDate = doc._Date.Length > 0 ? doc.Date : DateTime.Today;

				if (!(validatFrom <= docDate && validatTo > docDate))

				{
					w.Write("<span style='COLOR: red' title='{0}'>", MSG_NDS_ValidAt);
					w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
					w.Write("</span>");
				}
				else
				{
					w.Write(sl.StavkaNDS._Name.TrimEnd(new char[] { ' ', '%' }));
				}

				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				RenderNumber(w, sl._SummaOutNDS, scale, maxScale, " ");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				RenderNumber(w, sl._SummaNDS, scale, maxScale, " ");
				w.Write("</td>");

				w.Write("<td class=\"GridCell\" align=\"right\" noWrap>");
				RenderNumber(w, sl._Vsego, scale, maxScale, " ");
				w.Write("</td>");
				w.Write("</tr>");
				sl.RenderNaborDetails(w, 2, 3, 2, false);
				sl.RenderNaborOutDetails(w, 2, 3, 2, false);
			}

			w.Write("</table>");
		}


		void RenderFormula(HtmlTextWriter w)
		{
			//Формула
			if (ttn._FormulaDescr.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("colspan", "2");
				w.RenderBeginTag("td");
				w.Write(ttn._FormulaDescr);
				w.RenderEndTag();
				w.RenderEndTag();
			}
		}

		void RenderKurs(HtmlTextWriter w)
		{
			//Курс
			if (ttn._Kurs.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.AddAttribute("colspan", "2");
				w.RenderBeginTag("td");
				w.Write("&nbsp;1 у.е. = ");
				RenderNumber(w, ttn._Kurs, 0, 8, " ");
				if (ttn._Currency.Length > 0 && !ttn.Currency.Unavailable)
					w.Write(ttn.Currency.CurrencySymbol);
				if (ttn._Date.Length > 0)
					w.Write(" (на " + ttn.Date.ToString("dd.MM.yy") + ")");
				w.RenderEndTag();
				w.RenderEndTag();
			}

			if (ttn._Kurs.Length == 0)
			{
				w.Write("");
				return;
			}
		}


		void RenderItogo(HtmlTextWriter w)
		{
			//Итого
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.AddAttribute("colspan", "2");
			w.RenderBeginTag("td");
			RenderItogoDetails(w);
			w.RenderEndTag();
			w.RenderEndTag();
		}

		void RenderItogoDetails(HtmlTextWriter w)
		{
			if (ttn._MrisSales.Length == 0 && ttn._Usls.Length == 0)
				return;

			double kol = ttn.Kolichestvo_Mris;
			string advText = "";
			int s = 3;
			if (kol > 0 && ttn.MrisSales[0]._Unit.Length > 0)
			{
				advText = "&nbsp;" + HttpUtility.HtmlEncode(ttn.MrisSales[0].Unit._SymbolRus);
				s = ttn.MrisSales[0].Resource.GetScale4Unit(ttn.MrisSales[0]._Unit, s);
				advText += " " + ttn.GetKolichestvoUpakovka();
				advText = advText.Trim();
			}

			string _bgColorS = "gainsboro";
			string _bgColorU = "white";
			w.Write("<table style=\"WIDTH:100%;BORDER-COLLAPSE: collapse;\" cellpadding=1 cellspacing=0 border=1>");
			RenderGroupHeader(w, "<i><b>Итого по накладной:</b></i>", ((kol > 0) ? "5" : "4"), _bgColorS);
			w.Write("<tr>");
			RenderItogoTD(w, "&nbsp;", _bgColorS, "center", false, "");
			if (kol > 0)
				RenderItogoTD(w, "Кол-во", _bgColorS, "center", false, "");
			RenderItogoTD(w, "Сумма без НДС", _bgColorS, "center", false, "");
			RenderItogoTD(w, "Сумма НДС", _bgColorS, "center", false, "");
			RenderItogoTD(w, "Всего", _bgColorS, "center", false, "");
			w.Write("</tr>");

			decimal mris = (ttn._MrisSales.Length > 0 ? ttn.VsegoAll_Mris : 0);
			decimal usls = (ttn._Usls.Length > 0 ? ttn.VsegoAll_USL : 0);
			decimal vsego = mris + usls;
			string sVsego;
			int scale = ttn.CurrencyScale;

			if (ttn._MrisSales.Length > 0)
			{
				if (ttn._Usls.Length == 0)
					sVsego = RenderVsegoMoney1(vsego);
				else
					sVsego = V3.Number.FormatNumber(Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(mris, scale), ttn.CurrencyScale, ttn.CurrencyScale, " ");

				w.Write("<tr >");
				RenderItogoTD(w, "Продукты:", _bgColorS, "right", false, "");
				if (kol > 0)
					RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Double2Str(kol, 0), _bgColorU, "right", true, "", s, advText);
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaOutNDSAll_Mris, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaNDSAll_Mris, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, sVsego, _bgColorU, "right", false, "");
				w.Write("</tr>");
			}

			if (ttn._Usls.Length > 0)
			{
				if (ttn._MrisSales.Length == 0)
					sVsego = RenderVsegoMoney1(vsego);
				else
					sVsego = V3.Number.FormatNumber(Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(usls, scale), ttn.CurrencyScale, ttn.CurrencyScale, " ");

				w.Write("<tr>");
				RenderItogoTD(w, "Услуги:", _bgColorS, "right", false, "");
				if (kol > 0)
					RenderItogoTD(w, "&nbsp;", _bgColorS, "right", false, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaOutNDSAll_USL, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaNDSAll_USL, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, sVsego, _bgColorU, "right", false, "");
				w.Write("</tr>");
			}

			if (ttn._Usls.Length > 0 && ttn._MrisSales.Length > 0)
			{
				sVsego = RenderVsegoMoney1(vsego);

				w.Write("<tr>");
				RenderItogoTD(w, "Всего:", _bgColorS, "right", false, "");
				if (kol > 0)
					RenderItogoTD(w, "&nbsp;", _bgColorS, "right", false, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaOutNDSAll, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(ttn.SummaNDSAll, scale), _bgColorU, "right", true, "");
				RenderItogoTD(w, sVsego, _bgColorU, "right", false, "");
				w.Write("</tr>");
			}

			w.Write("</table>");
		}


		void RenderItogoTD(TextWriter w, string _val, string _bgColor, string _align, bool digit, string _class)
		{
			RenderItogoTD(w, _val, _bgColor, _align, digit, _class, 0, "");

		}
		void RenderItogoTD(TextWriter w, string _val, string _bgColor, string _align, bool digit, string _class, int s, string advText)
		{
			if (s == 0)
				s = ttn.CurrencyScale;

			w.Write("<td noWrap class=\"{2}\" style=\"BACKGROUND-COLOR:{0}\" align=\"{1}\">", _bgColor, _align, (_class.Length > 0) ? _class : "");
			if (digit)
				RenderNumber(w, _val, s, s, " ");
			else
				w.Write(_val);
			w.Write(advText);
			w.Write("</td>");
		}


		void RenderTransport(HtmlTextWriter w)
		{
			if (ttn._Doverennost.Length +
				ttn._Voditel.Length +
				ttn._Avtomobil.Length +
				ttn._AvtomobilNomer.Length +
				ttn._PritsepNomer.Length + ttn._TTNTr.Length == 0
				)
				return;
			w.RenderBeginTag("tr");
			w.AddAttribute("valign", "top");
			w.AddAttribute("colspan", "2");
			w.RenderBeginTag("td");
			RenderSpanHeaderTag(w, "<i>Транспорт:</i>");
			w.RenderEndTag();
			w.RenderEndTag();

			if (ttn._Doverennost.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.RenderBeginTag("td");
				w.Write(ttn.DoverennostField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				w.Write(ttn._Doverennost);
				w.RenderEndTag();
				w.RenderEndTag();
			}
			if (ttn._Voditel.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.RenderBeginTag("td");
				w.Write(ttn.VoditelField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				w.Write(ttn._Voditel);
				w.RenderEndTag();
				w.RenderEndTag();
			}
			if (ttn._Avtomobil.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.RenderBeginTag("td");
				w.Write(ttn.AvtomobilField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				w.Write(ttn._Avtomobil);
				w.RenderEndTag();
				w.RenderEndTag();
			}
			if (ttn._AvtomobilNomer.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.RenderBeginTag("td");
				w.Write(ttn.AvtomobilNomerField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				w.Write(ttn._AvtomobilNomer);
				w.RenderEndTag();
				w.RenderEndTag();
			}
			if (ttn._PritsepNomer.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.RenderBeginTag("td");
				w.Write(ttn.PritsepNomerField.Name + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				w.Write(ttn._PritsepNomer);
				w.RenderEndTag();
				w.RenderEndTag();
			}

			if (ttn._TTNTr.Length > 0)
			{
				if (!ttn.TTNTr.Unavailable)
				{
					w.RenderBeginTag("tr");
					w.RenderBeginTag("td");
					w.Write("&nbsp;");
					w.RenderEndTag();
					w.RenderBeginTag("td");
					w.Write(ttn.TTNTr.FullName);
					RenderError(w, ttn.PreRender_BaseDoc(ttn.TTNTr));
					w.RenderEndTag();
					w.RenderEndTag();
				}
			}
		}


		void RenderDescription(HtmlTextWriter w)
		{
			//Описание
			if (ttn._Description.Length > 0)
			{
				w.RenderBeginTag("tr");
				w.AddAttribute("valign", "top");
				w.RenderBeginTag("td");
				w.Write(rc4DocPage.GetString("lblDescription") + ":");
				w.RenderEndTag();
				w.RenderBeginTag("td");
				w.Write(ttn._Description);
				w.RenderEndTag();
				w.RenderEndTag();
			}
		}


		void RenderPostavschikSklad(HtmlTextWriter w)
		{
			Sklad2 s = GetSklad("1");

			if (s != null && !s.Unavailable)
			{
				w.Write("Cо склада : ");
				RenderSklad(w, s);
			}
			else if (s == null && ttn._Postavschik.Length > 0 && !ttn.Postavschik.Unavailable && ttn.Postavschik.HasBProject)
			{
				w.Write("<font size='1' color='red'>- не указан склад поставщика</font><br>");
			}
		}

		void RenderPlatelschikSklad(HtmlTextWriter w)
		{
			Sklad2 s = GetSklad("2");

			if (s != null && !s.Unavailable)
			{
				w.Write("На склад : ");
				RenderSklad(w, s);
			}
			else if (s == null && ttn._Platelschik.Length > 0 && !ttn.Platelschik.Unavailable && ttn.Platelschik.HasBProject)
			{
				w.Write("<font size='1' color='red'>- не указан склад плательщика</font><br>");
			}
		}

		void RenderSklad(HtmlTextWriter w, Sklad2 s)
		{
			RenderLinkSklad(w, s._ID);
			if (s._Hranitel.Length > 0 && !s.Hranitel.Unavailable)
				w.Write(s.Name + " в " + s.Hranitel._Name);
			else
				w.Write(s.Name);
			RenderLinkEnd(w);

		}

		Sklad2 GetSklad(string _inx)
		{
			Sklad2 s = null;
			Sale[] sales = ttn.MrisSales;

			foreach (Sale sl in sales)
			{
				if (sl._SkladFrom.Length > 0 && _inx.Equals("1"))
					return sl.SkladFrom;
				if (sl._SkladTo.Length > 0 && _inx.Equals("2"))
					return sl.SkladTo;
			}
			return s;
		}


		void RenderError(HtmlTextWriter w, string _ntf)
		{
			if (_ntf.Length == 0)
				return;
			_ntf = _ntf.Remove(0, 4);
			_ntf = " - " + _ntf.Replace("<ns>", "<br> - ");
			w.Write("<div style=\"color:red;font-size:7pt;font-family:Verdana;font-weight:normal;\">");
			w.Write(_ntf);
			w.Write("</div>");
		}


		void EditPosition(string _sl, string dialogResult)
		{
			bool UE;
			CheckFieldDogovorUE(out UE);

			if (dialogResult == null)
			{
				ChannelWrite();

				JS.Write("doSrvCmdAsync('EditPosition','{0}',Kesco.windowShowModalDialog('mris.aspx?id={0}&ue=" + ((UE) ? "1" : "0") + "&editable={1}',null,{2}));",
					_sl,
					DocEditable ? 1 : 0,
					AddJSArg(new V3.DialogWindowFeatures(600, 580, true, true).ToString()));
				return;
			}

			ChannelClose();
		}


		void EditPositionUsl(string _sl, string dialogResult)
		{
			bool UE;
			CheckFieldDogovorUE(out UE);

			if (dialogResult == null)
			{
				ChannelWrite();

				JS.Write("doSrvCmdAsync('EditPositionUsl','{0}',Kesco.windowShowModalDialog('factusl.aspx?id={0}&ue=" + ((UE) ? "1" : "0") + "&editMode={1}',null,{2}));",
					_sl,
					DocEditable ? 1 : 0,
					AddJSArg(new V3.DialogWindowFeatures(550, 450, true, true).ToString()));
				return;
			}
			ChannelClose();
		}


		void CheckFieldDogovorUE(out bool UE)
		{
			UE = false;

			if (ttn._Dogovor.Length > 0 && !ttn.Dogovor.Unavailable && !ttn.Dogovor.DataUnavailable)
			{
				V2.Docs.Doc dc = new V2.Docs.Doc(ttn._Dogovor);
				if (dc.Type.ChildOf(Kesco.Lib.Web.DocTypes.DocType._Dogovor))
				{
					if (ttn.Dogovor._VidVzaimoraschetov.Equals("0"))
						UE = ttn.Dogovor.UE;
					else
					{
						if (ttn.Dogovor._VidVzaimoraschetov.Equals("1") && ttn._Prilozhenie.Length > 0 && !ttn.Prilozhenie.Unavailable && !ttn.Prilozhenie.DataUnavailable)
							UE = ttn.Prilozhenie.UE;
					}
				}
			}
		}


		void DistribSale(string _sl, string dialogResult)
		{
			if (dialogResult == null)
			{
				JS.Write("doSrvCmd('DistribSale','{0}',Kesco.windowShowModalDialog('distribdoc.aspx?dvid={0}',null,{1}));",
					_sl,
					AddJSArg(new V3.DialogWindowFeatures(600, 550, true, true).ToString()));

				return;
			}
		}

		#region Pager

		private void Pager_CurrentPageChanged(object sender, EventArgs e)
		{
			RefreshPosition();
		}
		private void Pager_RowsPerPageChanged(object sender, EventArgs e)
		{
			RefreshPosition();
		}

		#endregion

		protected override void RenderMenuButtons(TextWriter w)
		{
			base.RenderMenuButtons(w);
			RenderNewVersionButton(w);
		}

		private void RenderNewVersionButton(TextWriter w)
		{
			w.Write("<input type='button' style='BACKGROUND: url(/Styles/Warning.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btNewVersion' value=' {0}' onclick=\"if(document.activeElement==this) Kesco.windowOpen('{1}','_self','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes')\">", resx.GetString("cmdNewVersion"), HttpUtility.JavaScriptStringEncode(Kesco.Lib.Web.Config.Settings.UriBuilder(ConfigurationManager.AppSettings["URI_Direction_NewVersion"], Request.QueryString)));
		}

	}
}
