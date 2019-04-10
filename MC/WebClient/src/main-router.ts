import {LogManager, autoinject, PLATFORM} from "aurelia-framework";
import {activationStrategy, RouterConfiguration, Router} from 'aurelia-router';
import {AppConfig} from "./app-config";

export var log = LogManager.getLogger('app.MainRouter');

@autoinject
export class MainRouter {
  
  private router: Router;
  
  //@autoinject gives appConfig
  constructor(private appConfig: AppConfig){
    log.debug('constructor');
  }

  configureRouter(config: RouterConfiguration, router: Router): void {
    log.debug('configureRouter');
    this.router = router;
    config.title = 'Accounting - Aurelia';
    if (this.appConfig == null){
      this.router.navigateToRoute('home');
    }
    config.map([
      
      {route: 'home', name: 'home', moduleId: PLATFORM.moduleName('home'), nav: true, title: 'Home'},
      
      {route: ['identity/login', '', 'index',], name: 'identity' + 'Login', moduleId: PLATFORM.moduleName('identity/login'), nav: false, title: 'Login'},
      {route: ['admin', 'identity/register'], name: 'identity' + 'Register', moduleId: PLATFORM.moduleName('identity/register'), nav: false, title: 'Register'},
      {route: 'identity/logout', name: 'identity' + 'Logout', moduleId: PLATFORM.moduleName('identity/logout'), nav: false, title: 'Logout'},
      
      {route: ['banks', 'banks/index'], name: 'banks' + 'Index', moduleId: PLATFORM.moduleName('Banks/Index'), nav: true, title: 'Banks'},
      {route: 'banks/create', name: 'banks' + 'Create', moduleId: PLATFORM.moduleName('Banks/Create'), nav: false, title: 'Banks'},
      {route: 'banks/edit/:id', name: 'banks' + 'Edit', moduleId: PLATFORM.moduleName('Banks/Edit'), nav: false, title: 'Banks'},
      {route: 'banks/delete/:id', name: 'banks' + 'Delete', moduleId: PLATFORM.moduleName('Banks/Delete'), nav: false, title: 'Banks'},
      {route: 'banks/details/:id', name: 'banks' + 'Details', moduleId: PLATFORM.moduleName('Banks/Details'), nav: false, title: 'Banks'}
    ]);
  }
  
}
  
