import Vue from "vue";
import Router from "vue-router";
import Home from "../views/Home.vue";
import Login from "../views/Login.vue";
import Logout from "../views/Logout.vue";
import Register from "../views/Register.vue";
import store from "../store/index";
import CardList from "../views/CardList.vue"
import DeckList from "../components/DeckList.vue";
import QuestionList from "../components/QuestionList.vue"
import CreateDeck from "../components/CreateDeck.vue"
import CreateCard from "../components/CreateCard.vue"
import ModifyCard from "../components/ModifyCard.vue"
import ModifyDeck from "../components/ModifyDeck.vue"
import StudySession from "../views/StudySession.vue"
import Result from "../views/Result.vue"

Vue.use(Router);

/**
 * The Vue Router is used to "direct" the browser to render a specific view component
 * inside of App.vue depending on the URL.
 *
 * It also is used to detect whether or not a route requires the user to have first authenticated.
 * If the user has not yet authenticated (and needs to) they are redirected to /login
 * If they have (or don't need to) they're allowed to go about their way.
 */

const router = new Router({
  mode: "history",
  base: process.env.BASE_URL,
  routes: [
    {
      path: "/",
      name: "home",
      component: Home,
      meta: {
        requiresAuth: false,
      },
    },
    {
      path: "/login",
      name: "login",
      component: Login,
      meta: {
        requiresAuth: false,
      },
    },
    {
      path: "/logout",
      name: "logout",
      component: Logout,
      meta: {
        requiresAuth: false,
      },
    },
    {
      path: "/register",
      name: "register",
      component: Register,
      meta: {
        requiresAuth: false,
      },
    },
    {
      path: "*",
      redirect: "/",
    },
    {
      path: '/user/:id',
      name: 'displayCardList',
      component: CardList
    },
    {
      path: '/deck',
      name: 'displayDeckList',
      component: DeckList
    },
    {
      path:'/card/deck/:id',
      name: "getCardsByDeck",
      component: QuestionList
    },
    {
      path: "/deck/add",
      name: "addDeck",
      component: CreateDeck
    },
    {
      path: "/deck/add/:id",
      name: "addCard",
      component: CreateCard
    },
    {
      path: "/card/modify/:id",
      name: "modifyCard",
      component: ModifyCard
    },
    {
      path: "/deck/modify/:id",
      name: "modifyDeck",
      component: ModifyDeck
    },
    {
      path: "/study",
      name: "studySession",
      component: StudySession
    },
    {
      path: "/results",
      name: "result",
      component: Result
    }
  ],
});

router.beforeEach((to, from, next) => {
  // Determine if the route requires Authentication
  const requiresAuth = to.matched.some((x) => x.meta.requiresAuth);

  // If it does and they are not logged in, send the user to "/login"
  if (requiresAuth && store.state.token === "") {
    next("/login");
  } else {
    // Else let them go to their next destination
    next();
  }
});

export default router;
