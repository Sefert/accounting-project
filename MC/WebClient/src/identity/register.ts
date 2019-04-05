import {LogManager, View, autoinject} from "aurelia-framework";
import {RouterConfiguration, Router} from 'aurelia-router';
import {BankService} from "../services/bank-service";
import {IBank} from "../interfaces/IBank";
import {json} from "aurelia-fetch-client";
import {IdentityService} from "../services/identity-service";
import {AppConfig} from "../app-config";

export var log = LogManager.getLogger('app.identity.register');

@autoinject
export class Register {
  
  constructor(private identityService: IdentityService,private appConfig: AppConfig, private router: Router){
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
}
