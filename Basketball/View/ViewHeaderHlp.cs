using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Commune.Basis;
using Commune.Html;
using Commune.Data;
using Shop.Engine;
using NitroBolt.Wui;
using Commune.Diagnostics;
using System.Web.UI.WebControls;

namespace Basketball
{
  public class ViewHeaderHlp
  {
    static BasketballContext context
    {
      get { return (BasketballContext)SiteContext.Default; }
    }

    static IStore store
    {
      get
      {
        return SiteContext.Default.Store;
      }
    }

    public static IHtmlControl GetHeader(HttpContext httpContext, SiteState state,
      LightObject currentUser, string kind, int? id, bool isForum)
    {
      return new HPanel(
        new HPanel(
          new HLink("/",
            new HPanel(
              new HImage(UrlHlp.ImageUrl("logo.gif"))
                .MediaTablet(new HStyle().Display("none")),
              new HImage(UrlHlp.ImageUrl("ball.jpg")).Display("none")
                .MediaTablet(new HStyle().InlineBlock())
            )
          ).PositionAbsolute().Top(11).Left(15)
            .MediaTablet(new HStyle().Top(7).Left(10)),
          ViewHeaderHlp.GetAuthBlock(httpContext, state, currentUser)
        ).PositionRelative().BoxSizing().Height(55).Align(false)
        .Padding(11, 15).MarginLeft(12).MarginRight(12)
          .Background(Decor.panelBackground)
          .MediaTablet(new HStyle().Height(47).PaddingV(7).MarginLeft(0).MarginRight(0))
          .MediaSmartfon(new HStyle().PaddingLeft(5).PaddingRight(5)),
        ViewHeaderHlp.GetMenu(state, currentUser, kind, id, isForum)
      );
    }

    public static IHtmlControl GetAuthBlock(HttpContext httpContext, SiteState state, LightObject currentUser)
    {
      HImage keyImage = new HImage(UrlHlp.ImageUrl("key.gif")).MarginRight(8).VAlign(false);

      if (currentUser == null)
      {
        return new HPanel(
					Decor.Button("Войти").Event("user_login", "", delegate { state.PopupHint = PopupKind.Authentication; }),
          Decor.ButtonGreen("Регистрация").MarginLeft(20).Event("user_register", "", delegate { state.PopupHint = PopupKind.Register; })
				).PositionRelative().InlineBlock().MarginTop(5);
      }

      //if (currentUser == null)
      //{
      //  return new HPanel(
      //    keyImage,
      //    new HTextEdit("authLogin").Width(90).MarginRight(5),
      //    new HPasswordEdit("authPassword").Width(90).MarginRight(5),
      //    Decor.Button("Войти").Event("user_login", "loginData", delegate (JsonData json)
      //    {
      //      string login = json.GetText("authLogin");
      //      string password = json.GetText("authPassword");

      //      WebOperation operation = state.Operation;

      //      if (!operation.Validate(login, "Введите логин"))
      //        return;

      //      if (!operation.Validate(password, "Введите пароль"))
      //        return;

      //      string xmlLogin = UserType.Login.CreateXmlIds("", login);
      //      LightObject user = SiteContext.Default.UserStorage.FindUser(xmlLogin);
      //      if (!operation.Validate(user == null, "Логин не найден"))
      //        return;
      //      if (!operation.Validate(user.Get(UserType.Password) != password, "Неверный пароль"))
      //        return;

      //      if (!operation.Validate(user.Get(UserType.NotConfirmed), "Ваш аккаунт не подтвержден через электронную почту. Письмо для подтверждения выслано вам на почту еще раз."))
      //      {
      //        try
      //        {
      //          BasketballHlp.SendRegistrationConfirmation(user.Id, login, user.Get(UserType.Email));
      //        }
      //        catch (Exception ex)
      //        {
      //          Logger.WriteException(ex);
      //        }
      //        return;
      //      }

      //      if (!operation.Validate(BasketballHlp.IsBanned(user),
      //        string.Format("Вы заблокированы до {0} и не можете войти на сайт",
      //          user.Get(BasketballUserType.BannedUntil)?.ToLocalTime().ToString("dd-MM-yyyy HH:mm")
      //        )
      //      ))
      //        return;


      //      httpContext.SetUserAndCookie(xmlLogin);
      //    }
      //    ),
      //    new HPanel(
      //      new HPanel(new HLink("/register", "Регистрация"))
      //        .MediaSmartfon(new HStyle().InlineBlock()),
      //      new HPanel(new HLink("/passwordreset", "Забыли пароль"))
      //        .MediaSmartfon(new HStyle().InlineBlock().MarginLeft(10))
      //    ).Align(true).InlineBlock().MarginLeft(5).FontSize("80%").VAlign(false)
      //      .MediaSmartfon(new HStyle().Block().MarginLeft(18))
      //  ).EditContainer("loginData").PositionRelative().InlineBlock().MarginTop(10)
      //    .MediaTablet(new HStyle().MarginTop(5))
      //    .MediaSmartfon(new HStyle().MarginTop(0));
      //}

      HButton moderatorButton = null;
      if (currentUser.Get(BasketballUserType.IsModerator))
      {
        moderatorButton = new HButton("",
          std.BeforeAwesome(@"\f1e2", 0)
        ).Title("Режим модерирования").MarginRight(3).MarginLeft(5).FontSize(14)
        .Color(state.ModeratorMode ? Decor.redColor : Decor.disabledColor)
        .Event("moderator_mode_set", "", delegate
        {
          state.ModeratorMode = !state.ModeratorMode;
        });
      }

      return new HPanel(
        keyImage,
        new HLabel("Здравствуйте,").MarginRight(5),
        new HLink(UrlHlp.ShopUrl("user", currentUser.Id), currentUser.Get(UserType.FirstName)).FontBold(),
        new HLabel("!"),
        moderatorButton,
        Decor.Button("Выйти").MarginLeft(5).Event("user_logout", "", delegate (JsonData json)
        {
          httpContext.Logout();
        }
        )
      ).InlineBlock().MarginTop(10)
      .MediaTablet(new HStyle().MarginTop(5));
    }

    public static IHtmlControl GetMenu(SiteState state, LightObject currentUser, string kind, int? id, bool isForum)
    {
      LightSection main = store.Sections.FindMenu("main");

      List<IHtmlControl> items = new List<IHtmlControl>();
      foreach (LightSection section in main.Subsections)
      {
        bool isSelected = kind == "page" && id == section.Id;
        string designKind = section.Get(SectionType.DesignKind);
				if (designKind == "news" && kind == "news")
					isSelected = true;
				//hack захардкодена статья с правилами
				else if (designKind == "articles" && kind == "article" && id != 118210)
					isSelected = true;
				else if (designKind == "forum" && isForum)
					isSelected = true;
				else if (designKind == "rules" && id == 118210)
					isSelected = true;

				string url = designKind != "rules" ? UrlHlp.ShopUrl("page", section.Id) :
					section.Get(SectionType.Link);

				items.Add(
          ViewHeaderHlp.GetMenuItem(state, section.NameInMenu, url, isSelected)
        );
      }

			items.Add(
				ViewHeaderHlp.GetMenuItem(state, "Обсуждаемое", "/discussed", kind == "discussed")
					.Display("none").MediaTablet(new HStyle().InlineBlock())
          .Media(600, new HStyle().PositionAbsolute().Right(2).Bottom(2))
			 );

			if (state.EditMode)
      {
        items.Add(DecorEdit.AdminGroupPanel(true, main.Id));
      }

			items.Add(GetSearchPanel(state));

      return new HPanel(
        new HPanel(
          items.ToArray()
        ),
        GetDialogItem(state, currentUser, kind)
      ).PositionRelative().Align(true).Padding(3, 60, 2, 2).Background(Decor.menuBackground)
			.Media(480, new HStyle().PaddingRight(20));
    }

		static IHtmlControl GetSearchPanel(SiteState state)
		{
			string editName = "searchText";
			string buttonName = "searchButton";
			string contentName = "searchContent";

      return new HPanel(
        new HTextEdit(editName, new HPlaceholder(new HTone().Color("#ccc")).ToStyles())
          .BoxSizing().Width(150).Placeholder("Поиск по тегам")
          .Padding(6).TabIndex(1).Color("#fff").Border("none").Background("none")
          .CssAttribute("user-select", "none").CssAttribute("outline", "none")
          .OnKeyDown(string.Format(";; if (e.keyCode == 13) $('.{0}').click();", buttonName)),
        new HButton(buttonName, " ",
          std.BeforeAwesome(@"\f002", 0).FontSize(18).Color(Decor.menuColor)
        ).PositionAbsolute().Left(0).Top(5).MarginLeft(12)
        .Title("Найти тег")
        .Event("search_tag", contentName,
          delegate (JsonData json)
          {
            string searchQuery = json.GetText(editName);
            if (searchQuery == null || searchQuery.Length < 1)
            {
              state.Operation.Message = "Введите тег";
              return;
            }

            int[] tagIds = context.Tags.SearchByTags(context.FabricConnection, searchQuery);
            if (tagIds.Length == 0)
            {
              state.Operation.Message = "Ничего не найдено";
              return;
            }

            if (tagIds.Length == 1)
            {
              state.RedirectUrl = ViewTagHlp.TagUrl(tagIds[0], 0);
              return;
            }

            state.Option.Set(OptionType.SearchQuery, searchQuery);
            state.Option.Set(OptionType.FoundTagIds, tagIds);
          }
        )
      ).EditContainer(contentName).InlineBlock().PositionRelative().FontSize(12)
        .PaddingLeft(35).PaddingRight(10).MarginLeft(17).MarginBottom(4).MarginTop(3)
        .Background("rgba(255,255,255,0.2)").Border("1px solid #aaa").BorderRadius(15)
        .Media(720, new HStyle().MarginRight(200))
        .MediaSmartfon(new HStyle().MarginLeft(10).MarginRight(0))
        .Media(360, new HStyle().Block().MarginLeft(5).MarginRight(110));
		}

		static IHtmlControl GetDialogItem(SiteState state, LightObject currentUser, string kind)
    {
      if (currentUser == null)
        return null;

      RowLink unreadRow = context.UnreadDialogLink.FindRow(DialogReadType.UnreadByUserId, currentUser.Id);
      HAfter after = null;
      if (unreadRow != null)
      {
        after = new HAfter().Content(unreadRow.Get(DialogReadType.Count).ToString())
          .Align(null).MarginLeft(8).FontBold().TextDecoration("none")
          .InlineBlock().BoxSizing().Size(20, 20).LineHeight(18)
          .BorderRadius("50%").Background(Decor.redColor);
      }

      HPanel labelPanel = new HPanel(
        new HLabel("Личные сообщения", after, new HHover().TextDecoration("none"))
          .Padding(7, 17, 8, 17).LineHeight(20).TextDecoration("underline")
          .MediaTablet(new HStyle().Display("none")),
        new HLabel("", std.BeforeAwesome(@"\f086", 0).FontSize(20).VAlign(-2), after)
          .Padding(7, 17, 8, 17).LineHeight(20)
          .Display("none").MediaTablet(new HStyle().InlineBlock())
      ).InlineBlock();

      if (kind != "dialog")
        labelPanel.Color(Decor.menuColor);
      else
        labelPanel.Color(Decor.menuSelectedColor).FontBold().Background(Decor.menuSelectedBackground);

      return new HPanel(
        new HLink(UrlHlp.ShopUrl("dialog", null),
          labelPanel
        )
      ).InlineBlock().PositionAbsolute().Right(2).Top(3);
    }

    public static IHtmlControl GetMenuItem(SiteState state, string nameInMenu, string url, bool isSelected)
    {
      HLabel label = new HLabel(nameInMenu, new HHover().TextDecoration("none"))
        .Padding(10, 17, 12, 17).TextDecoration("underline")
        .Media(360, new HStyle().PaddingH(12));

      if (!isSelected)
        label.Color(Decor.menuColor);
      else
        label.Color(Decor.menuSelectedColor).FontBold().Background(Decor.menuSelectedBackground);

      return new HPanel(
        //new HLink(UrlHlp.ShopUrl("page", section.Id),
				new HLink(url,
          label
        )
      ).InlineBlock();
    }

    public static IHtmlControl GetRegisterPopup(HttpContext httpContext, SiteState state)
    {
      return DecorEdit.GetPopupView(480,
        new HPanel(
				  Decor.Title("Регистрация"),
					Decor.PopupCloseButton(state),
					Decor.AuthEdit("Логин (*):", "login"),
				  Decor.AuthEdit("Ваше имя (*):", "yourname"),
				  Decor.AuthEdit("E-mail (*):", "email"),
				  Decor.PropertyEdit("Пароль (*):", new HPasswordEdit("password")),
				  Decor.PropertyEdit("Введите пароль ещё раз (*):", new HPasswordEdit("passwordRepeat")),
				  new HPanel(
					  Decor.Button("Зарегистрироваться").Event("user_registration", "registerData",
						  delegate (JsonData json)
						  {
							  string login = json.GetText("login");
							  string name = json.GetText("yourname");
							  string email = json.GetText("email");
							  string password = json.GetText("password");
							  string passwordRepeat = json.GetText("passwordRepeat");

							  WebOperation operation = state.Operation;

							  if (!operation.Validate(login, "Не задан логин"))
								  return;
							  if (!operation.Validate(email, "Не задана электронная почта"))
								  return;
							  if (!operation.Validate(!email.Contains("@"), "Некорректный адрес электронной почты"))
								  return;
							  if (!operation.Validate(name, "Не задано имя"))
								  return;
							  if (!operation.Validate(password, "Не задан пароль"))
								  return;
							  if (!operation.Validate(password != passwordRepeat, "Повтор не совпадает с паролем"))
								  return;

							  foreach (LightObject userObj in context.UserStorage.All)
							  {
								  if (!operation.Validate(userObj.Get(UserType.Email)?.ToLower() == email?.ToLower(),
									  "Пользователь с такой электронной почтой уже существует"))
									  return;
							  }

							  ObjectBox box = new ObjectBox(context.UserConnection, "1=0");

							  int? createUserId = box.CreateUniqueObject(UserType.User,
								  UserType.Login.CreateXmlIds("", login), null);
							  if (!operation.Validate(createUserId == null,
								  "Пользователь с таким логином уже существует"))
							  {
								  return;
							  }

							  LightObject user = new LightObject(box, createUserId.Value);
							  FabricHlp.SetCreateTime(user);
							  user.Set(UserType.Email, email);
							  user.Set(UserType.FirstName, name);
							  user.Set(UserType.Password, password);
							  user.Set(UserType.NotConfirmed, true);

							  box.Update();

							  SiteContext.Default.UserStorage.Update();

							  Logger.AddMessage("Зарегистрирован пользователь: {0}, {1}, {2}", user.Id, login, email);

							  try
							  {
								  BasketballHlp.SendRegistrationConfirmation(user.Id, login, email);

								  Logger.AddMessage("Отправлено письмо с подтверждением регистрации.");
							  }
							  catch (Exception ex)
							  {
								  Logger.WriteException(ex);

								  //operation.Validate(true, string.Format("Непредвиденная ошибка при отправке подтверждения: {0}", ex.Message));
								  //return;
							  }

							  //string xmlLogin = UserType.Login.CreateXmlIds("", login);
							  //HttpContext.Current.SetUserAndCookie(xmlLogin);

							  //operation.Complete("Вы успешно зарегистрированы!", "");

							  state.RedirectUrl = "/confirmation";
						  }
					  )
				  ).PaddingTop(5)

				).EditContainer("registerData").PositionRelative().Align(true).Padding(15, 25, 35, 25).Background(Decor.panelBackground)
			);
    }

		public static IHtmlControl GetAuthenticationPopup(HttpContext httpContext, SiteState state)
		{
			return DecorEdit.GetPopupView(480,
				new HPanel(
					Decor.Title("Вход"),
					Decor.PopupCloseButton(state),
					Decor.AuthEdit("Логин", "authLogin"),
					Decor.PropertyEdit("Пароль", new HPasswordEdit("authPassword")).MarginBottom(20),
          new HPanel(
					  Decor.Button("Войти").Align(null)
						  .Event("user_authentication", "authenticationData", delegate (JsonData json)
						  {
							  string login = json.GetText("authLogin");
							  string password = json.GetText("authPassword");

							  WebOperation operation = state.Operation;

							  if (!operation.Validate(login, "Введите логин"))
								  return;

							  if (!operation.Validate(password, "Введите пароль"))
								  return;

							  string xmlLogin = UserType.Login.CreateXmlIds("", login);
							  LightObject user = SiteContext.Default.UserStorage.FindUser(xmlLogin);
							  if (!operation.Validate(user == null, "Логин не найден"))
								  return;
							  if (!operation.Validate(user.Get(UserType.Password) != password, "Неверный пароль"))
								  return;

							  if (!operation.Validate(user.Get(UserType.NotConfirmed), "Ваш аккаунт не подтвержден через электронную почту. Письмо для подтверждения выслано вам на почту еще раз."))
							  {
								  try
								  {
									  BasketballHlp.SendRegistrationConfirmation(user.Id, login, user.Get(UserType.Email));
								  }
								  catch (Exception ex)
								  {
									  Logger.WriteException(ex);
								  }
								  return;
							  }

							  if (!operation.Validate(BasketballHlp.IsBanned(user),
								  string.Format("Вы заблокированы до {0} и не можете войти на сайт",
									  user.Get(BasketballUserType.BannedUntil)?.ToLocalTime().ToString("dd-MM-yyyy HH:mm")
								  )
							  ))
								  return;


							  httpContext.SetUserAndCookie(xmlLogin);

							  state.ResetPopup();
						  }),
					  new HPanel(
						  new HLink("/passwordreset", "Забыли пароль").FontWeight("600")
						  //new HLink($"/{PageKind.PasswordReset}", "Забыли пароль?").FontWeight(600).MarginRight(3)
						  //new HButton("Забыли пароль?").FontWeight("600").Color(Decor.linkColor).MarginRight(3)
						  //	.Event("password_restore", "", delegate { state.PopupHint = PopupKind.PasswordRestore; })
					  ).InlineBlock().Align(false)
              .PositionAbsolute().Right(0).Top(3)
          ).PositionRelative()

				).EditContainer("authenticationData").PositionRelative().Align(true).Padding(15, 25, 35, 25).Background(Decor.panelBackground) //.BorderRadius(6)
			);
		}
	}
}