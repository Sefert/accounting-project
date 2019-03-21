import {LogManager, autoinject, PLATFORM} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';

export var log = LogManager.getLogger('app.MainRouter');

@autoinject
export class MainRouter {
  
  private router: Router;
  
  constructor(){
    log.debug('constructor');
  }

  configureRouter(config: RouterConfiguration, router: Router): void {
    log.debug('configureRouter');
    this.router = router;
    config.title = 'Aurelia';
    config.map([
      {route: ['', 'home'], name: 'home', moduleId: PLATFORM.moduleName('home'), 
        nav: true, title: 'Home'},
      {route: ['banks', 'banks/index'], name: 'banks' + 'Index',
        moduleId: PLATFORM.moduleName('banks/index'),
        nav: true, title: 'Banks'},
      {route: 'banks/create', name: 'banks' + 'Create',
        moduleId: PLATFORM.moduleName('banks/create'),
        nav: false, title: 'Banks'}
    ]);
  }
}
  
