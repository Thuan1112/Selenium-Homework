import { BasePage } from "./base-page";
import { Element } from "../core/element/element";
import { Account } from "../data-object/account";

export class LoginPage {
  emailTextbox: Element;
  passwordTextbox: Element;
  loginButton: Element;

  constructor() {
    this.emailTextbox = new Element("input[name = 'email']");
    this.passwordTextbox = new Element("input[name = 'password']");
    this.loginButton = new Element("button[value = 'Login']");
  }

  async login(loginInfo: Account) {
    await this.emailTextbox.type(loginInfo.email);
    await this.passwordTextbox.type(loginInfo.password);
    await this.loginButton.click();
  }
}
