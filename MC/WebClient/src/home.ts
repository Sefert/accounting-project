import {LogManager, autoinject, View} from "aurelia-framework";
import {RouteConfig, NavigationInstruction} from "aurelia-router";
import {RouterConfiguration, Router} from 'aurelia-router';

export var log = LogManager.getLogger('app.Home');

@autoinject
export class Home {
  
  constructor(){
    log.debug('constructor');
  }
  // ======= View LifeCYcle events ========
  created(owningVIew: View, myView: View){
    log.debug('created');
  }
  
  bind(bindingContext: Object, OverrideContext: Object){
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
  // ======= Router Events =======
  canActivate(params: any, routerConfig: RouteConfig, navigationInstruction: NavigationInstruction){
    log.debug('canActivate');
  }
  
  activate(params: any, routerConfig: RouteConfig, navigationInstruction: NavigationInstruction){
    log.debug('activate');
  }
  
  canDeactivate(){
    log.debug('canDeactivate');
  }
  
  deactivate(){
    log.debug('deactivate');
  }
}
