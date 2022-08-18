<template>
  <div class="home">
    <h1>Welcome to QuizIt!</h1>
    <!-- <p>Welcome to QuizProduct!</p> -->
    <deck-list v-if="$store.state.token" />
    <div class="head" v-if="!$store.state.token">
      <h2 class="header">
        Welcome to QuizIt, a fun flashcard app that is designed for everyone,
        from children in elementary school, to adults studying in college!
      </h2>
      <h3 class="whatcando">What does our app let you do?</h3>
      <h4 class="featheader">
        Great question! Within our app, you can do many things, including:
      </h4>
      <ul class="features">
        <li class="list-item">- Create Decks</li>
        <li class="list-item">- Create Flashcards</li>
        <li class="list-item">- Start and Finish Study Sessions</li>
        <li class="list-item">- Get Detailed Results After Study Sessions</li>
        <li class="list-item">- Edit Cards and Decks</li>
        <li class="list-item">- Create Multiple Decks</li>
      </ul>
      <h2 class="footer">Think you might like it? <router-link class="link" v-bind:to="{name: 'login'}"><i> Try it Out! </i></router-link></h2>
    </div>
  </div>
</template>

<script>
import DeckList from "../components/DeckList.vue";
export default {
  name: "home",
  components: {
    DeckList,
  },
};
</script>
<style>
.home {
  padding: 2rem 4rem;
  height: 100vh;
  width: 100vw;
}

.home > h1 {
  display: flex;
  justify-content: center;
  margin-bottom: 4rem;
  font-family: "DynaPuff";
}

.container > .class > h1 {
  background: black;
  margin-bottom: 10px;
}
.header {
  display: flex;
  margin-top: 40px;
  justify-content: center;
  text-align: center;
}
.whatcando {
  margin-top: 40px;
  text-align: center;
  display: flex;
  justify-content: center;
}
.featheader {
  margin-top: 40px;
  display: flex;
  justify-content: center;
  text-align: center;
}
.featheader {
  font-weight: bold;
  text-align: center;
}

.list-item {
  text-align: center;
  display: flex;
  justify-content: center;
  font-weight: bold;
  margin-top: 40px;
  margin-bottom: 40px;
  font-size: 18px;
}
.footer {
  text-align: center;
  display: flex;
  justify-content: center;
  font-size: 20px;
}
.link {
  margin-left: 10px;
}
</style>
