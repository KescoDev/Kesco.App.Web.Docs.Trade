using Kesco.Lib.Web.DBManager;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace Trade
{
	public partial class Contact :  V3.EntityPage
	{

		int PersonID
		{
			get { return GetQueryStringIntParameter( "personid" ); }
		}

		int Inx
		{
			get { return GetQueryStringIntParameter( "inx" ); }
		}


		protected override void V3_Init()
		{
			base.V3_Init ();

			fContact.DataSource.Person.Set(PersonID);
			fContact.DataSource.Person.Fixed=fContact.DataSource.Person.Enabled=true;

			if (Inx>2)
			{
				fContact.DataSource.Type.Set(1,FOptItemFlags.Equals);
				fContact.DataSource.Type.Fixed=fContact.DataSource.Type.Enabled=true;
			}

			if (!postRequest)
				JS.Write("document.getElementById('fPerson').innerHTML={0};",AddJSArg(GetPersonName()));
		}


		string GetPersonName()
		{

			V2.Person p = new V2.Person(PersonID.ToString());
			if (p.Unavailable)
				return "Лицо с кодом #"+ p._ID + " не доступно";
			return p._Name;
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "Accept": Accept(); break;

				default: base.V3_ProcessClientCommand (name); break;
			}
		}


		bool PreSave()
		{
			if (fContact.Value.Length==0)
			{
				V3CS_Alert("Выберите контакт");
				return false;
			}
			return true;
		}


		private void Accept()
		{
			if (PreSave())
			{
				JS.Write("window.returnValue={0};window.opener=this;  window.close();",AddJSArg(fContact.ValueText));
			}
		}

	}
}
