import {LogManager, autoinject, PLATFORM} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';

export var log = LogManager.getLogger('app.MainRouter');

@autoinject
export class MainRouter {
  
  private router: Router;
  
  constructor(){
    log.debug('constructor')
  }

  configureRouter(config: RouterConfiguration, router: Router): void {
    log.debug('configureRouter');
    this.router = router;
    config.title = 'Aurelia';
    config.map([
      {route: ['', 'home'], name: 'home', moduleId: PLATFORM.moduleName('home')},
    ]);
  }
}
  
