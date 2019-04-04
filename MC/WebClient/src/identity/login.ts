import {LogManager, View, autoinject} from "aurelia-framework";
import {RouteConfig, NavigationInstruction, Router} from "aurelia-router";
import {BankService} from "../services/bank-service";
import {IBank} from "../interfaces/IBank";
import {json} from "aurelia-fetch-client";
import {IdentityService} from "../services/identity-service";
import {IIdentity} from "../interfaces/IIdentity";
import {AppConfig} from "../app-config";

export var log = LogManager.getLogger('app.identity.login');

@autoinject
export class Login {

  //TODO: Remove email and password
  private email: string = "m@m.com";
  private password: string = "Password";

  private identity: IIdentity;
  
  constructor(private identityService: IdentityService,private appConfig: AppConfig, private router: Router)
  {
    log.debug('constructor');
  }
  
  created(owningView: View, myView: View){
    log.debug('created');
  }

  bind(bindingContext: Object, overrideContext: Object){
    log.debug('bind');
  }

  attached(){
    log.debug('attached');
  }

  detached(){
    log.debug('detached');
  }

  unbind(){
    log.debug('unbind');
  }

  // ============= Router Events =============
  canActivate(params: any, routerConfig: RouteConfig, navigationInstruction: NavigationInstruction) {
    log.debug('canActivate');
  }

  activate(params: any, routerConfig: RouteConfig, navigationInstruction: NavigationInstruction) {
    log.debug('activate');
  }

  canDeactivate() {
    log.debug('canDeactivate');
  }

  deactivate() {
    log.debug('deactivate');
  }

  // ============ View Methods ===========
  submit(): void{
    log.debug("submit", this.email, this.password);
    this.identityService.login(this.email, this.password)
      .then(jwtDTO => {
        if (jwtDTO.token !== undefined){
          log.debug("submit token", jwtDTO.token);
          this.appConfig.jwt = jwtDTO.token;
          this.router.navigateToRoute('home');
        }
      });

  }
}
