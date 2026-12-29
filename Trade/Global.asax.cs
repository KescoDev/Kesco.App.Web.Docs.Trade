using System;
using System.Collections;
using Kesco;
using Kesco.Lib.Log;


namespace Trade
{
	public class Global : System.Web.HttpApplication
	{
		private static string _slanciId = null;
		/// <summary>
		/// Идентификатор компании "ОАО Сланцы" - нужен для внесения особых изменений в ТТН для данного лица.
		/// </summary>
		public static string SlanciId
		{
			get
			{
				if( _slanciId == null )
					_slanciId = System.Configuration.ConfigurationSettings.AppSettings[ "SlanciId" ];
				return _slanciId;
			}
		}

		public static string domain
		{
			get
			{
				string d = System.Configuration.ConfigurationSettings.AppSettings[ "domain" ];
				if( d == null || d.Length == 0 )
				{
					string ex = "В web.config отсутствует параметр 'domain'";
					throw new Exception( ex );
				}
				return d;
			}
		}


		protected void Application_Start( Object sender, EventArgs e )
		{
			//первоначальная инициализация приложения
            LogModule log = new LogModule(Kesco.Lib.Web.Config.Settings.appName);
            log.Init(Kesco.Lib.Web.Config.Settings.smtpServer, Kesco.Lib.Web.Config.Settings.email_Support);
			log.OnDispose += new DisposeEventHandler(log_OnDispose);
			Kesco.Lib.Log.Logger.Init( log );

            Kesco.Lib.Web.Config.Env.DBM_Config = new Kesco.Lib.Web.Config.ConfigModule();
            Kesco.Lib.Web.DataObjectModel.Env.Resources = new Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.ResourcesModule();
            Kesco.Lib.Web.DataObjectModel.Env.Buh = new Kesco.Lib.Web.DataObjectModel.Business.V2.Buh.BuhModule();
            
            Kesco.Lib.Web.DataObjectModel.Env.Corporate = new Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate.CorporateModule();
			Kesco.Lib.Web.DataObjectModel.Env.Docs = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DocsModule();
			Kesco.Lib.Web.DataObjectModel.Env.Persons = new Kesco.Lib.Web.DataObjectModel.Business.V2.Persons.PersonsModule();
		
		}


		private void log_OnDispose(LogModule sender)
		{
            sender.Init(Kesco.Lib.Web.Config.Settings.smtpServer, Kesco.Lib.Web.Config.Settings.email_Support);
		}


		protected void Session_Start( Object sender, EventArgs e )
		{
		}


		protected void Application_BeginRequest( Object sender, EventArgs e )
		{
			if( Request.Url.Host.IndexOf( domain ) == -1 )
			{
				UriBuilder uriBuilder = new UriBuilder( Request.Url );
				uriBuilder.Host = Server.MachineName + "." + domain;
				Response.Redirect( uriBuilder.Uri.ToString(), false);
			}
		}


		protected void Application_EndRequest( Object sender, EventArgs e )
		{
		}


		protected void Application_AuthenticateRequest( Object sender, EventArgs e )
		{
		}


		protected void Application_Error( Object sender, EventArgs e )
		{
			Exception ex = Server.GetLastError();
			Kesco.Lib.Log.Logger.WriteEx( ex );
		}


		protected void Session_End( Object sender, EventArgs e )
		{
		}


		protected void Application_End( Object sender, EventArgs e )
		{
		}

	}
}